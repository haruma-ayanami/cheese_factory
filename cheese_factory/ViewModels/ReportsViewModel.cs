using ClosedXML.Excel;
using CommunityToolkit.Mvvm.Input;
using cheese_factory.Data;
using cheese_factory.Services.Dialog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace cheese_factory.ViewModels;

public class ReportsViewModel : BaseViewModel
{
    private readonly IDbContextFactory<CheeseFactoryDbContext> _contextFactory;
    private readonly IDialogService _dialogService;
    private bool _isBusy;

    public ReportsViewModel(IDbContextFactory<CheeseFactoryDbContext> contextFactory, IDialogService dialogService)
    {
        _contextFactory = contextFactory;
        _dialogService = dialogService;
        Title = "Отчеты";
        ExportCommand = new AsyncRelayCommand(ExportAsync);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public IAsyncRelayCommand ExportCommand { get; }

    private async Task ExportAsync()
    {
        var dialog = new SaveFileDialog
        {
            Title = "Сохранить отчет Cheese Factory",
            Filter = "Excel workbook (*.xlsx)|*.xlsx",
            FileName = $"cheese_factory_report_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            IsBusy = true;
            await using var context = await _contextFactory.CreateDbContextAsync();

            var milk = await context.MilkBatches
                .AsNoTracking()
                .Select(item => new
                {
                    item.Id,
                    item.BatchNumber,
                    item.FormationDate,
                    item.TotalVolume,
                    item.QualityCategory,
                    item.BatchStatus,
                    item.RejectionReason,
                    item.MilkingId
                })
                .ToListAsync();

            var production = await context.ProductionBatches
                .AsNoTracking()
                .Select(item => new
                {
                    item.Id,
                    item.BatchNumber,
                    item.StartDate,
                    item.PlannedReadyDate,
                    item.ActualReadyDate,
                    item.PlannedWeight,
                    item.ActualWeight,
                    item.AgingStatus,
                    item.BatchStatus,
                    item.CheeseSortId,
                    item.TechnologistEmployeeId,
                    item.CheeseMakerEmployeeId
                })
                .ToListAsync();

            var stock = await context.FinishedProducts
                .AsNoTracking()
                .Select(item => new
                {
                    item.Id,
                    item.PackageNumber,
                    item.Weight,
                    item.PackagingDate,
                    item.ExpirationDate,
                    item.CurrentStatus,
                    item.StoragePlace,
                    item.AccountingPrice,
                    item.ProductionBatchId,
                    item.PackerEmployeeId
                })
                .ToListAsync();

            var sales = await context.Orders
                .AsNoTracking()
                .Select(item => new
                {
                    item.Id,
                    item.OrderNumber,
                    item.OrderDate,
                    item.PlannedShipmentDate,
                    item.DeliveryMethod,
                    item.OrderStatus,
                    item.PaymentStatus,
                    item.OrderAmount,
                    item.PaymentAmount,
                    item.PaymentDate,
                    item.CustomerId,
                    item.ContractId,
                    item.ManagerEmployeeId
                })
                .ToListAsync();

            using var workbook = new XLWorkbook();
            AddSheet(workbook, "Партии молока", milk);
            AddSheet(workbook, "Производство", production);
            AddSheet(workbook, "Склад", stock);
            AddSheet(workbook, "Заказы", sales);
            workbook.SaveAs(dialog.FileName);

            _dialogService.ShowInfo("Отчет успешно сохранен в Excel.");
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Ошибка экспорта отчета: {GetReadableError(ex)}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static void AddSheet<T>(XLWorkbook workbook, string sheetName, IEnumerable<T> rows)
    {
        var worksheet = workbook.Worksheets.Add(sheetName);
        var properties = typeof(T).GetProperties();

        for (var column = 0; column < properties.Length; column++)
        {
            var cell = worksheet.Cell(1, column + 1);
            cell.Value = properties[column].Name;
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#EAF2FF");
        }

        var rowIndex = 2;
        foreach (var row in rows)
        {
            for (var column = 0; column < properties.Length; column++)
            {
                var value = properties[column].GetValue(row);
                worksheet.Cell(rowIndex, column + 1).Value = value switch
                {
                    null => string.Empty,
                    DateTime date => date.ToString("dd.MM.yyyy"),
                    decimal number => number.ToString("0.###"),
                    _ => value.ToString() ?? string.Empty
                };
            }

            rowIndex++;
        }

        worksheet.Columns().AdjustToContents();
    }

    private static string GetReadableError(Exception exception)
    {
        var current = exception;
        while (current.InnerException is not null)
        {
            current = current.InnerException;
        }

        return current.Message;
    }
}
