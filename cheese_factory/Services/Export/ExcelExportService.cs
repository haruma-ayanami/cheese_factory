using ClosedXML.Excel;

namespace cheese_factory.Services.Export;

public class ExcelExportService : IExcelExportService
{
    public void ExportToExcel<T>(IEnumerable<T> data, string filePath, string sheetName = "Отчет")
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(sheetName);
        var properties = typeof(T).GetProperties();

        for (var column = 0; column < properties.Length; column++)
        {
            worksheet.Cell(1, column + 1).Value = properties[column].Name;
            worksheet.Cell(1, column + 1).Style.Font.Bold = true;
        }

        var row = 2;
        foreach (var item in data)
        {
            for (var column = 0; column < properties.Length; column++)
            {
                worksheet.Cell(row, column + 1).Value = properties[column].GetValue(item)?.ToString() ?? string.Empty;
            }

            row++;
        }

        worksheet.Columns().AdjustToContents();
        workbook.SaveAs(filePath);
    }
}
