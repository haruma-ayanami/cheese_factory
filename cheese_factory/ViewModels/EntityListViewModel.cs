using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using CommunityToolkit.Mvvm.Input;
using cheese_factory.Repositories;
using cheese_factory.Services.Crud;
using cheese_factory.Services.Dialog;
using Microsoft.Extensions.DependencyInjection;

namespace cheese_factory.ViewModels;

public abstract class EntityListViewModel<TEntity> : BaseViewModel, ILoadableViewModel where TEntity : class, new()
{
    private readonly IGenericRepository<TEntity> _repository;
    private readonly IDialogService _dialogService;
    private readonly IEntityEditorService _editorService;
    private ObservableCollection<TEntity> _items = new();
    private TEntity? _selectedItem;
    private string _searchText = string.Empty;
    private bool _isBusy;

    protected EntityListViewModel(IGenericRepository<TEntity> repository, IDialogService dialogService, string title)
    {
        _repository = repository;
        _dialogService = dialogService;
        _editorService = App.Services.GetRequiredService<IEntityEditorService>();
        Title = title;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        SearchCommand = new AsyncRelayCommand(LoadAsync);
        AddCommand = new AsyncRelayCommand(AddAsync);
        EditCommand = new AsyncRelayCommand(EditAsync, () => SelectedItem is not null);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedItem is not null);
    }

    public ObservableCollection<TEntity> Items
    {
        get => _items;
        set => SetProperty(ref _items, value);
    }

    public TEntity? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetProperty(ref _selectedItem, value))
            {
                EditCommand.NotifyCanExecuteChanged();
                DeleteCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                SearchCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public IAsyncRelayCommand LoadCommand { get; }
    public IAsyncRelayCommand SearchCommand { get; }
    public IAsyncRelayCommand AddCommand { get; }
    public IAsyncRelayCommand EditCommand { get; }
    public IAsyncRelayCommand DeleteCommand { get; }

    public virtual async Task LoadAsync()
    {
        try
        {
            IsBusy = true;
            var data = await _repository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                data = data.Where(item => MatchesSearch(item, SearchText)).ToList();
            }

            Items = new ObservableCollection<TEntity>(data);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Ошибка загрузки данных: {GetReadableError(ex)}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    protected virtual async Task AddAsync()
    {
        var entity = new TEntity();

        if (!_editorService.Edit(entity, $"Добавление: {Title}"))
        {
            return;
        }

        try
        {
            IsBusy = true;
            await _repository.AddAsync(entity);
            await LoadAsync();
            _dialogService.ShowInfo("Запись успешно добавлена.");
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Ошибка добавления записи: {GetReadableError(ex)}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    protected virtual async Task EditAsync()
    {
        if (SelectedItem is null)
        {
            return;
        }

        var entityForEdit = CloneScalarProperties(SelectedItem);

        if (!_editorService.Edit(entityForEdit, $"Изменение: {Title}"))
        {
            return;
        }

        try
        {
            IsBusy = true;
            var updated = await _repository.UpdateAsync(entityForEdit);
            await LoadAsync();

            if (updated)
            {
                _dialogService.ShowInfo("Изменения сохранены.");
            }
            else
            {
                _dialogService.ShowInfo("Запись не найдена в базе данных. Возможно, она уже была удалена. Список обновлен.");
            }
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Ошибка сохранения записи: {GetReadableError(ex)}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    protected virtual async Task DeleteAsync()
    {
        if (SelectedItem is null)
        {
            return;
        }

        if (!_dialogService.Confirm("Удалить выбранную запись? Если на нее ссылаются другие таблицы, SQL Server может запретить удаление."))
        {
            return;
        }

        try
        {
            IsBusy = true;
            var deleted = await _repository.DeleteAsync(SelectedItem);
            SelectedItem = null;
            await LoadAsync();

            if (deleted)
            {
                _dialogService.ShowInfo("Запись удалена.");
            }
            else
            {
                _dialogService.ShowInfo("Запись не найдена в базе данных. Возможно, она уже была удалена. Список обновлен.");
            }
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Ошибка удаления: {GetReadableError(ex)}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static bool MatchesSearch(TEntity item, string searchText)
    {
        var normalizedSearch = searchText.Trim().ToLower(CultureInfo.CurrentCulture);

        return typeof(TEntity).GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanRead)
            .Where(property => IsSimpleType(property.PropertyType))
            .Select(property => property.GetValue(item))
            .Where(value => value is not null)
            .Select(value => Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty)
            .Any(text => text.ToLower(CultureInfo.CurrentCulture).Contains(normalizedSearch));
    }

    private static TEntity CloneScalarProperties(TEntity source)
    {
        var clone = new TEntity();
        var properties = typeof(TEntity).GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanRead && property.CanWrite)
            .Where(property => IsSimpleType(property.PropertyType));

        foreach (var property in properties)
        {
            property.SetValue(clone, property.GetValue(source));
        }

        return clone;
    }

    private static bool IsSimpleType(Type type)
    {
        var actualType = Nullable.GetUnderlyingType(type) ?? type;
        return actualType.IsPrimitive
               || actualType.IsEnum
               || actualType == typeof(string)
               || actualType == typeof(decimal)
               || actualType == typeof(DateTime)
               || actualType == typeof(Guid);
    }

    private static string GetReadableError(Exception exception)
    {
        var current = exception;
        while (current.InnerException is not null)
        {
            current = current.InnerException;
        }

        var message = current.Message;

        if (message.Contains("DELETE statement conflicted", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("REFERENCE constraint", StringComparison.OrdinalIgnoreCase))
        {
            return "Нельзя удалить запись, потому что она используется в других таблицах. Сначала удалите или измените связанные записи.";
        }

        if (message.Contains("conflicted with the FOREIGN KEY constraint", StringComparison.OrdinalIgnoreCase))
        {
            return "Выбрана несуществующая связанная запись. Проверьте поля со списками и повторите сохранение.";
        }

        return message;
    }
}
