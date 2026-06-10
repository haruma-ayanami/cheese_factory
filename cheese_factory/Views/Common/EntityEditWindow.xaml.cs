using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using cheese_factory.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace cheese_factory.Views.Common;

public partial class EntityEditWindow : Window
{
    private readonly CheeseFactoryDbContext _context;
    private readonly object _entity;
    private readonly Type _entityClrType;
    private readonly Dictionary<IProperty, FrameworkElement> _controls = new();
    private readonly Dictionary<IProperty, IForeignKey> _foreignKeysByProperty = new();
    private readonly StoreObjectIdentifier _storeObject;

    public EntityEditWindow(CheeseFactoryDbContext context, object entity, string title)
    {
        InitializeComponent();

        _context = context;
        _entity = entity;
        _entityClrType = entity.GetType();

        var entityType = _context.Model.FindEntityType(_entityClrType)
            ?? throw new InvalidOperationException($"Тип {_entityClrType.Name} не зарегистрирован в DbContext.");

        _storeObject = StoreObjectIdentifier.Table(entityType.GetTableName() ?? _entityClrType.Name, entityType.GetSchema());

        Title = title;
        HeaderTextBlock.Text = title;

        foreach (var foreignKey in entityType.GetForeignKeys())
        {
            foreach (var property in foreignKey.Properties)
            {
                _foreignKeysByProperty[property] = foreignKey;
            }
        }

        BuildForm(entityType);
    }

    private void BuildForm(IEntityType entityType)
    {
        FieldsHost.Children.Clear();
        _controls.Clear();

        var editableProperties = entityType.GetProperties()
            .Where(property => !property.IsShadowProperty())
            .Where(property => !property.IsPrimaryKey())
            .Where(property => property.PropertyInfo is not null && property.PropertyInfo.CanRead && property.PropertyInfo.CanWrite)
            .OrderBy(property => _foreignKeysByProperty.ContainsKey(property) ? 1 : 0)
            .ThenBy(property => property.PropertyInfo!.MetadataToken)
            .ToList();

        foreach (var property in editableProperties)
        {
            var row = CreateFieldRow(property);
            FieldsHost.Children.Add(row);
        }
    }

    private FrameworkElement CreateFieldRow(IProperty property)
    {
        var propertyInfo = property.PropertyInfo!;
        var labelText = GetColumnTitle(property);
        var requiredMark = property.IsNullable ? string.Empty : " *";

        var container = new Border
        {
            Margin = new Thickness(0, 0, 0, 14),
            Padding = new Thickness(14),
            Background = System.Windows.Media.Brushes.White,
            BorderBrush = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#E5E7EB")!,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(14)
        };

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var label = new TextBlock
        {
            Text = labelText + requiredMark,
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = FontWeights.SemiBold,
            Foreground = (System.Windows.Media.Brush)FindResource("PrimaryTextBrush"),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 16, 0)
        };

        var editor = CreateEditor(property, propertyInfo);
        Grid.SetColumn(label, 0);
        Grid.SetColumn(editor, 1);

        grid.Children.Add(label);
        grid.Children.Add(editor);
        container.Child = grid;

        _controls[property] = editor;
        return container;
    }

    private FrameworkElement CreateEditor(IProperty property, PropertyInfo propertyInfo)
    {
        if (_foreignKeysByProperty.TryGetValue(property, out var foreignKey))
        {
            return CreateLookupComboBox(property, foreignKey, propertyInfo);
        }

        var propertyType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
        var currentValue = propertyInfo.GetValue(_entity);

        if (propertyType == typeof(DateTime))
        {
            var datePicker = new DatePicker
            {
                SelectedDate = currentValue is DateTime date && date != default ? date : property.IsNullable ? null : DateTime.Today,
                FontSize = 14,
                MinHeight = 36
            };
            return datePicker;
        }

        if (propertyType == typeof(bool))
        {
            return new CheckBox
            {
                IsChecked = currentValue as bool?,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        var maxLength = property.GetMaxLength();
        var textBox = new TextBox
        {
            Text = Convert.ToString(currentValue, CultureInfo.CurrentCulture) ?? string.Empty,
            MinHeight = maxLength >= 250 ? 92 : 38,
            MaxLength = maxLength ?? 0,
            TextWrapping = TextWrapping.Wrap,
            AcceptsReturn = maxLength >= 250,
            VerticalScrollBarVisibility = maxLength >= 250 ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled,
            FontSize = 14
        };

        return textBox;
    }

    private ComboBox CreateLookupComboBox(IProperty property, IForeignKey foreignKey, PropertyInfo propertyInfo)
    {
        var items = new List<LookupItem>();

        if (property.IsNullable)
        {
            items.Add(new LookupItem(null, "— не выбрано —"));
        }

        items.AddRange(LoadLookupItems(foreignKey.PrincipalEntityType));

        var comboBox = new ComboBox
        {
            ItemsSource = items,
            DisplayMemberPath = nameof(LookupItem.Display),
            SelectedValuePath = nameof(LookupItem.Id),
            SelectedValue = NormalizeSelectedValue(propertyInfo.GetValue(_entity), property.ClrType),
            MinHeight = 38,
            IsTextSearchEnabled = true,
            IsEditable = false,
            FontSize = 14
        };

        if (!property.IsNullable && comboBox.SelectedIndex < 0 && items.Count > 0)
        {
            comboBox.SelectedIndex = 0;
        }

        return comboBox;
    }

    private static object? NormalizeSelectedValue(object? value, Type propertyType)
    {
        if (value is null)
        {
            return null;
        }

        var targetType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        if (targetType == typeof(int) && value is int intValue && intValue <= 0)
        {
            return null;
        }

        return value;
    }

    private IEnumerable<LookupItem> LoadLookupItems(IEntityType principalEntityType)
    {
        var keyProperty = principalEntityType.FindPrimaryKey()?.Properties.FirstOrDefault();
        var keyInfo = keyProperty?.PropertyInfo;

        if (keyInfo is null)
        {
            return Enumerable.Empty<LookupItem>();
        }

        var setMethod = typeof(DbContext)
            .GetMethods()
            .First(method => method.Name == nameof(DbContext.Set)
                             && method.IsGenericMethod
                             && method.GetParameters().Length == 0)
            .MakeGenericMethod(principalEntityType.ClrType);

        var dbSet = setMethod.Invoke(_context, null);
        if (dbSet is not IEnumerable enumerable)
        {
            return Enumerable.Empty<LookupItem>();
        }

        var result = new List<LookupItem>();
        foreach (var item in enumerable)
        {
            var id = keyInfo.GetValue(item);
            result.Add(new LookupItem(id, BuildDisplayName(item, principalEntityType, keyInfo)));
        }

        return result.OrderBy(item => item.Display).ToList();
    }

    private static string BuildDisplayName(object entity, IEntityType entityType, PropertyInfo keyInfo)
    {
        var type = entity.GetType();
        var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanRead)
            .Where(property => property.PropertyType == typeof(string) || property.PropertyType == typeof(int) || property.PropertyType == typeof(decimal) || property.PropertyType == typeof(DateTime))
            .ToList();

        var priorityNames = new[]
        {
            "LastName", "FirstName", "MiddleName", "Name", "Title", "Login", "PersonnelNumber",
            "InventoryNumber", "BatchNumber", "PackageNumber", "OrderNumber", "ContractNumber", "CompanyName",
            "CustomerName", "Number"
        };

        var selected = new List<string>();
        foreach (var priority in priorityNames)
        {
            var property = properties.FirstOrDefault(prop => prop.Name.Equals(priority, StringComparison.OrdinalIgnoreCase));
            if (property is null)
            {
                continue;
            }

            var value = property.GetValue(entity);
            var text = ConvertValueToDisplayText(value);
            if (!string.IsNullOrWhiteSpace(text))
            {
                selected.Add(text);
            }

            if (selected.Count >= 3)
            {
                break;
            }
        }

        if (selected.Count == 0)
        {
            selected.AddRange(properties
                .Where(prop => prop.Name != keyInfo.Name)
                .Select(prop => ConvertValueToDisplayText(prop.GetValue(entity)))
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .Take(2));
        }

        var id = keyInfo.GetValue(entity);
        var body = selected.Count > 0 ? string.Join(" ", selected) : entityType.ClrType.Name;
        return $"{id} — {body}";
    }

    private static string ConvertValueToDisplayText(object? value)
    {
        return value switch
        {
            null => string.Empty,
            DateTime date => date.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture),
            decimal number => number.ToString("0.###", CultureInfo.CurrentCulture),
            _ => Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty
        };
    }

    private string GetColumnTitle(IProperty property)
    {
        return property.GetColumnName(_storeObject) ?? property.Name;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var errors = new List<string>();

        foreach (var pair in _controls)
        {
            var property = pair.Key;
            var propertyInfo = property.PropertyInfo!;
            var control = pair.Value;

            if (!TrySetValue(property, propertyInfo, control, errors))
            {
                continue;
            }
        }

        if (errors.Count > 0)
        {
            ValidationTextBlock.Text = string.Join(Environment.NewLine, errors.Take(4));
            return;
        }

        DialogResult = true;
        Close();
    }

    private bool TrySetValue(IProperty property, PropertyInfo propertyInfo, FrameworkElement control, List<string> errors)
    {
        var title = GetColumnTitle(property);
        var targetType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
        var isNullable = property.IsNullable || Nullable.GetUnderlyingType(property.ClrType) is not null;

        try
        {
            if (control is ComboBox comboBox)
            {
                var selectedValue = comboBox.SelectedValue;
                if (selectedValue is null)
                {
                    if (!isNullable)
                    {
                        errors.Add($"Поле \"{title}\" обязательно для заполнения.");
                        return false;
                    }

                    propertyInfo.SetValue(_entity, null);
                    return true;
                }

                propertyInfo.SetValue(_entity, Convert.ChangeType(selectedValue, targetType, CultureInfo.InvariantCulture));
                return true;
            }

            if (control is DatePicker datePicker)
            {
                if (datePicker.SelectedDate is null)
                {
                    if (!isNullable)
                    {
                        errors.Add($"Поле \"{title}\" обязательно для заполнения.");
                        return false;
                    }

                    propertyInfo.SetValue(_entity, null);
                    return true;
                }

                propertyInfo.SetValue(_entity, datePicker.SelectedDate.Value.Date);
                return true;
            }

            if (control is CheckBox checkBox)
            {
                if (checkBox.IsChecked is null && !isNullable)
                {
                    errors.Add($"Поле \"{title}\" обязательно для заполнения.");
                    return false;
                }

                propertyInfo.SetValue(_entity, checkBox.IsChecked ?? false);
                return true;
            }

            if (control is TextBox textBox)
            {
                var rawText = textBox.Text?.Trim() ?? string.Empty;

                if (targetType == typeof(string))
                {
                    if (string.IsNullOrWhiteSpace(rawText) && !isNullable)
                    {
                        errors.Add($"Поле \"{title}\" обязательно для заполнения.");
                        return false;
                    }

                    propertyInfo.SetValue(_entity, string.IsNullOrEmpty(rawText) && isNullable ? null : rawText);
                    return true;
                }

                if (string.IsNullOrWhiteSpace(rawText))
                {
                    if (!isNullable)
                    {
                        errors.Add($"Поле \"{title}\" обязательно для заполнения.");
                        return false;
                    }

                    propertyInfo.SetValue(_entity, null);
                    return true;
                }

                var value = ConvertText(rawText, targetType);
                propertyInfo.SetValue(_entity, value);
                return true;
            }
        }
        catch (Exception ex)
        {
            errors.Add($"Поле \"{title}\": {ex.Message}");
            return false;
        }

        return true;
    }

    private static object ConvertText(string text, Type targetType)
    {
        if (targetType == typeof(int))
        {
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var intValue) ||
                int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out intValue))
            {
                return intValue;
            }

            throw new FormatException("нужно ввести целое число.");
        }

        if (targetType == typeof(decimal))
        {
            var normalized = text.Replace(',', '.');
            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var decimalValue) ||
                decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimalValue))
            {
                return decimalValue;
            }

            throw new FormatException("нужно ввести число. Например: 12,5.");
        }

        if (targetType == typeof(double))
        {
            var normalized = text.Replace(',', '.');
            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var doubleValue) ||
                double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out doubleValue))
            {
                return doubleValue;
            }

            throw new FormatException("нужно ввести число.");
        }

        if (targetType == typeof(DateTime))
        {
            if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dateValue))
            {
                return dateValue;
            }

            throw new FormatException("нужно ввести дату.");
        }

        return Convert.ChangeType(text, targetType, CultureInfo.CurrentCulture);
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
