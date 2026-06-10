using System;
using System.IO;
using System.Windows;
using cheese_factory.Data;
using cheese_factory.Repositories;
using cheese_factory.Services.Auth;
using cheese_factory.Services.Database;
using cheese_factory.Services.Crud;
using cheese_factory.Services.Dialog;
using cheese_factory.Services.Export;
using cheese_factory.Services.Navigation;
using cheese_factory.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace cheese_factory;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;
    public static IConfiguration Configuration { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        Configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        Services = serviceCollection.BuildServiceProvider();

        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        var connectionString = Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Не найдена строка подключения DefaultConnection в appsettings.json.");

        services.AddDbContextFactory<CheeseFactoryDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        services.AddSingleton<IDialogService, DialogService>();
        services.AddTransient<IEntityEditorService, EntityEditorService>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDatabaseConnectionService, DatabaseConnectionService>();
        services.AddScoped<IExcelExportService, ExcelExportService>();
        services.AddSingleton<INavigationService, NavigationService>();

        services.AddTransient<LoginViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<PeopleViewModel>();
        services.AddTransient<PositionsViewModel>();
        services.AddTransient<EmployeesViewModel>();
        services.AddTransient<UsersViewModel>();
        services.AddTransient<SectorsViewModel>();
        services.AddTransient<AnimalsViewModel>();
        services.AddTransient<AnimalMovementsViewModel>();
        services.AddTransient<FeedsViewModel>();
        services.AddTransient<RationsViewModel>();
        services.AddTransient<FeedingFactsViewModel>();
        services.AddTransient<VeterinaryInspectionsViewModel>();
        services.AddTransient<InseminationsViewModel>();
        services.AddTransient<MilkingsViewModel>();
        services.AddTransient<MilkYieldsViewModel>();
        services.AddTransient<MilkBatchesViewModel>();
        services.AddTransient<CheeseSortsViewModel>();
        services.AddTransient<ProductionBatchesViewModel>();
        services.AddTransient<MilkBatchCompositionsViewModel>();
        services.AddTransient<FinishedProductsViewModel>();
        services.AddTransient<CustomersViewModel>();
        services.AddTransient<ContractsViewModel>();
        services.AddTransient<OrdersViewModel>();
        services.AddTransient<OrderItemsViewModel>();
        services.AddTransient<OrderAssembliesViewModel>();
        services.AddTransient<ShipmentsViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<SettingsViewModel>();

        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
    }
}
