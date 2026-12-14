using DocumentFormat.OpenXml.Spreadsheet;
using OfficeOpenXml;
using System.Data;

namespace YoutubeApi.Infrastructure.IO
{
    public static class ListImportHelper
    {
        /// <summary>
        /// Reads the values of <paramref name="columnName"/> from the first worksheet, skipping the header in row 1.
        /// Empty cells are skipped, values are trimmed and duplicates removed (first occurrence wins).
        /// Cells with formula errors yield their formula text instead of the error value.
        /// Returns an empty array for an empty or header-only sheet.
        /// </summary>
        /// <exception cref="ArgumentException">No file path was given.</exception>
        /// <exception cref="FileNotFoundException">The file does not exist.</exception>
        /// <exception cref="InvalidDataException">The file is not a valid .xlsx package.</exception>
        public static string[] GetColumnValuesFromExcelFileIgnoreFormularErrors(string filePath, string columnName)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("No file path given.", nameof(filePath));
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found", filePath);

            using var package = new ExcelPackage(new FileInfo(filePath));
            if (package.Workbook.Worksheets.Count == 0)
                return [];

            var ws = package.Workbook.Worksheets[0];
            if (ws.Dimension is null || ws.Dimension.End.Row < 2)
                return [];

            var values = new List<string>();
            var seen = new HashSet<string>();
            for (int row = 2; row <= ws.Dimension.End.Row; row++)
            {
                var cell = ws.Cells[$"{columnName}{row}"];
                var value = (cell.Value is ExcelErrorValue ? cell.Formula : cell.Text)?.Trim();
                if (!string.IsNullOrEmpty(value) && seen.Add(value))
                    values.Add(value);
            }
            return values.ToArray();
        }

        public static string[] GetValuesFromCsvFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found", filePath);
            }

            var csvContent = File.ReadAllText(filePath);
            var values = csvContent.Split(',');

            return values;
        }
    }
}
