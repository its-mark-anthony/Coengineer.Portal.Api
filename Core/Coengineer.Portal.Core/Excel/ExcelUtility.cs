using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;

namespace Coengineer.Portal.Core
{
    public class ExcelUtility
    {
        public static IList<string> GetColumns(MemoryStream stream, ExcelWorksheet worksheet)
        {
            if (stream == null || stream.Length <= 0) throw new FileNotFoundException($"Memory Stream is empty!");

            var columns = new List<string>();
            using (var package = new ExcelPackage(stream))
            {
                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                for (int col = startCell.Column; col <= endCell.Column; col++)
                {
                    var colHeader = worksheet.Cells[1, col].Value.ToString();
                    columns.Add(colHeader);
                }
            }
            return columns;
        }
    }
}
