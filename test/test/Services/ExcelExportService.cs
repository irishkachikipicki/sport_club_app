using OfficeOpenXml;
using System.Data;

namespace SportClubManagement.Services
{
    public class ExcelExportService
    {
        public bool ExportToExcel(DataTable data, string fileName, out string fullPath)
        {
            fullPath = string.Empty;

            try
            {
                // Установка контекста лицензии
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                // Создание Excel файла
                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Данные");

                // Заголовки
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = data.Columns[i].ColumnName;
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                }

                // Данные
                for (int row = 0; row < data.Rows.Count; row++)
                {
                    for (int col = 0; col < data.Columns.Count; col++)
                    {
                        worksheet.Cells[row + 2, col + 1].Value = data.Rows[row][col];
                    }
                }

                // Автоподбор ширины
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Сохранение
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                fullPath = Path.Combine(desktopPath, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                package.SaveAs(new FileInfo(fullPath));

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта: {ex.Message}", ex);
            }
        }
    }
}