using cheese_factory.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace cheese_factory.Services.Navigation;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public object GetViewModel(string key)
    {
        return key switch
        {
            "Dashboard" => _serviceProvider.GetRequiredService<DashboardViewModel>(),
            "People" => _serviceProvider.GetRequiredService<PeopleViewModel>(),
            "Positions" => _serviceProvider.GetRequiredService<PositionsViewModel>(),
            "Employees" => _serviceProvider.GetRequiredService<EmployeesViewModel>(),
            "Users" => _serviceProvider.GetRequiredService<UsersViewModel>(),
            "Sectors" => _serviceProvider.GetRequiredService<SectorsViewModel>(),
            "Animals" => _serviceProvider.GetRequiredService<AnimalsViewModel>(),
            "AnimalMovements" => _serviceProvider.GetRequiredService<AnimalMovementsViewModel>(),
            "Feeds" => _serviceProvider.GetRequiredService<FeedsViewModel>(),
            "Rations" => _serviceProvider.GetRequiredService<RationsViewModel>(),
            "FeedingFacts" => _serviceProvider.GetRequiredService<FeedingFactsViewModel>(),
            "VeterinaryInspections" => _serviceProvider.GetRequiredService<VeterinaryInspectionsViewModel>(),
            "Inseminations" => _serviceProvider.GetRequiredService<InseminationsViewModel>(),
            "Milkings" => _serviceProvider.GetRequiredService<MilkingsViewModel>(),
            "MilkYields" => _serviceProvider.GetRequiredService<MilkYieldsViewModel>(),
            "MilkBatches" => _serviceProvider.GetRequiredService<MilkBatchesViewModel>(),
            "CheeseSorts" => _serviceProvider.GetRequiredService<CheeseSortsViewModel>(),
            "ProductionBatches" => _serviceProvider.GetRequiredService<ProductionBatchesViewModel>(),
            "MilkBatchCompositions" => _serviceProvider.GetRequiredService<MilkBatchCompositionsViewModel>(),
            "FinishedProducts" => _serviceProvider.GetRequiredService<FinishedProductsViewModel>(),
            "Customers" => _serviceProvider.GetRequiredService<CustomersViewModel>(),
            "Contracts" => _serviceProvider.GetRequiredService<ContractsViewModel>(),
            "Orders" => _serviceProvider.GetRequiredService<OrdersViewModel>(),
            "OrderItems" => _serviceProvider.GetRequiredService<OrderItemsViewModel>(),
            "OrderAssemblies" => _serviceProvider.GetRequiredService<OrderAssembliesViewModel>(),
            "Shipments" => _serviceProvider.GetRequiredService<ShipmentsViewModel>(),
            "Reports" => _serviceProvider.GetRequiredService<ReportsViewModel>(),
            "Settings" => _serviceProvider.GetRequiredService<SettingsViewModel>(),
            _ => _serviceProvider.GetRequiredService<DashboardViewModel>()
        };
    }
}
