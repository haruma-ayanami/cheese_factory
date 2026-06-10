using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using cheese_factory.Services.Navigation;

namespace cheese_factory.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    private object? _currentView;
    private string _currentTitle = "Главная панель";

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        Title = "Cheese Factory";
        NavigateCommand = new RelayCommand<string>(Navigate);
        NavigationGroups = BuildNavigationGroups();
        Navigate("Dashboard");
    }

    public ObservableCollection<NavigationGroup> NavigationGroups { get; }

    public object? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public string CurrentTitle
    {
        get => _currentTitle;
        set => SetProperty(ref _currentTitle, value);
    }

    public IRelayCommand<string> NavigateCommand { get; }

    private void Navigate(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return;
        }

        CurrentView = _navigationService.GetViewModel(key);

        var item = NavigationGroups.SelectMany(group => group.Items).FirstOrDefault(menuItem => menuItem.Key == key);
        CurrentTitle = item?.Title ?? "Главная панель";
    }

    private static ObservableCollection<NavigationGroup> BuildNavigationGroups()
    {
        return new ObservableCollection<NavigationGroup>
        {
            new()
            {
                Title = "Обзор",
                Items =
                {
                    new NavigationMenuItem { Key = "Dashboard", Title = "Главная панель", Description = "Краткая статистика производства" },
                    new NavigationMenuItem { Key = "Reports", Title = "Отчеты", Description = "Экспорт и аналитика" }
                }
            },
            new()
            {
                Title = "Персонал и доступ",
                Items =
                {
                    new NavigationMenuItem { Key = "People", Title = "Люди", Description = "ФИО и контакты" },
                    new NavigationMenuItem { Key = "Positions", Title = "Должности", Description = "Производственные роли" },
                    new NavigationMenuItem { Key = "Employees", Title = "Сотрудники", Description = "Сотрудники предприятия" },
                    new NavigationMenuItem { Key = "Users", Title = "Пользователи", Description = "Учетные записи системы" }
                }
            },
            new()
            {
                Title = "Ферма",
                Items =
                {
                    new NavigationMenuItem { Key = "Sectors", Title = "Секторы", Description = "Помещения и зоны фермы" },
                    new NavigationMenuItem { Key = "Animals", Title = "Животные", Description = "Карточки животных" },
                    new NavigationMenuItem { Key = "AnimalMovements", Title = "Перемещения животных", Description = "История переводов по секторам" }
                }
            },
            new()
            {
                Title = "Кормление и ветеринария",
                Items =
                {
                    new NavigationMenuItem { Key = "Feeds", Title = "Корма", Description = "Справочник кормов" },
                    new NavigationMenuItem { Key = "Rations", Title = "Рационы", Description = "Рационы по секторам" },
                    new NavigationMenuItem { Key = "FeedingFacts", Title = "Факты кормления", Description = "Фактическая выдача кормов" },
                    new NavigationMenuItem { Key = "VeterinaryInspections", Title = "Ветеринарные осмотры", Description = "Журнал осмотров" },
                    new NavigationMenuItem { Key = "Inseminations", Title = "Осеменение", Description = "Журнал осеменения" }
                }
            },
            new()
            {
                Title = "Молоко и сыроварня",
                Items =
                {
                    new NavigationMenuItem { Key = "Milkings", Title = "Дойки", Description = "Сеансы доения" },
                    new NavigationMenuItem { Key = "MilkYields", Title = "Удои", Description = "Молоко по животным" },
                    new NavigationMenuItem { Key = "MilkBatches", Title = "Партии молока", Description = "Сформированные партии молока" },
                    new NavigationMenuItem { Key = "CheeseSorts", Title = "Сорта сыра", Description = "Справочник сортов" },
                    new NavigationMenuItem { Key = "ProductionBatches", Title = "Производственные партии", Description = "Созревание и выпуск сыра" },
                    new NavigationMenuItem { Key = "MilkBatchCompositions", Title = "Состав партий молока", Description = "Связь молока и производства" },
                    new NavigationMenuItem { Key = "FinishedProducts", Title = "Готовая продукция", Description = "Склад упаковок сыра" }
                }
            },
            new()
            {
                Title = "Продажи и отгрузка",
                Items =
                {
                    new NavigationMenuItem { Key = "Customers", Title = "Покупатели", Description = "Клиенты и магазины" },
                    new NavigationMenuItem { Key = "Contracts", Title = "Договоры", Description = "Договоры покупателей" },
                    new NavigationMenuItem { Key = "Orders", Title = "Заказы", Description = "Заказы покупателей" },
                    new NavigationMenuItem { Key = "OrderItems", Title = "Позиции заказов", Description = "Состав заказов" },
                    new NavigationMenuItem { Key = "OrderAssemblies", Title = "Сборка заказов", Description = "Передача продукции в заказ" },
                    new NavigationMenuItem { Key = "Shipments", Title = "Отгрузки", Description = "Доставка и документы" }
                }
            },
            new()
            {
                Title = "Система",
                Items =
                {
                    new NavigationMenuItem { Key = "Settings", Title = "Настройки", Description = "Параметры приложения" }
                }
            }
        };
    }
}
