using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using cheese_factory.Data;
using Microsoft.EntityFrameworkCore;

namespace cheese_factory.ViewModels;

public class DashboardViewModel : BaseViewModel, ILoadableViewModel
{
    private readonly IDbContextFactory<CheeseFactoryDbContext> _contextFactory;
    private ObservableCollection<DashboardCard> _cards = new();

    public DashboardViewModel(IDbContextFactory<CheeseFactoryDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
        Title = "Главная панель";
        LoadCommand = new AsyncRelayCommand(LoadAsync);
    }

    public ObservableCollection<DashboardCard> Cards
    {
        get => _cards;
        set => SetProperty(ref _cards, value);
    }

    public IAsyncRelayCommand LoadCommand { get; }

    public async Task LoadAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var animals = await context.Animals.AsNoTracking().CountAsync();
        var milkBatches = await context.MilkBatches.AsNoTracking().CountAsync();
        var productionBatches = await context.ProductionBatches.AsNoTracking().CountAsync();
        var finishedProducts = await context.FinishedProducts.AsNoTracking().CountAsync();
        var orders = await context.Orders.AsNoTracking().CountAsync();
        var shipments = await context.Shipments.AsNoTracking().CountAsync();

        Cards = new ObservableCollection<DashboardCard>
        {
            new() { Title = "Животные", Value = animals.ToString(), Description = "Всего карточек животных" },
            new() { Title = "Партии молока", Value = milkBatches.ToString(), Description = "Сформированные партии" },
            new() { Title = "Производство", Value = productionBatches.ToString(), Description = "Производственные партии" },
            new() { Title = "Готовая продукция", Value = finishedProducts.ToString(), Description = "Упаковки на учете" },
            new() { Title = "Заказы", Value = orders.ToString(), Description = "Заказы покупателей" },
            new() { Title = "Отгрузки", Value = shipments.ToString(), Description = "Документы отгрузки" }
        };
    }
}
