namespace cheese_factory.Services.Export;

public interface IExcelExportService
{
    void ExportToExcel<T>(IEnumerable<T> data, string filePath, string sheetName = "Отчет");
}
