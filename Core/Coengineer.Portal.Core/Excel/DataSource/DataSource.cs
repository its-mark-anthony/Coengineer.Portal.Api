using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;
using PdfRpt.Core.Contracts;

namespace Coengineer.Portal.Core
{
    public class ExcelDataReaderDataSource : IDataSource
    {
        private readonly ExcelWorksheet _worksheet;
        private readonly MemoryStream _memoryStream;

        public ExcelDataReaderDataSource(MemoryStream memoryStream, ExcelWorksheet worksheet)
        {
            _worksheet = worksheet;
            _memoryStream = memoryStream;
        }

        public IEnumerable<IList<CellData>> Rows()
        {
            if (_memoryStream == null || _memoryStream.Length <= 0) throw new FileNotFoundException($"Memory Stream is empty!");

            using (var package = new ExcelPackage(_memoryStream))
            {
                var startCell = _worksheet.Dimension.Start;
                var endCell = _worksheet.Dimension.End;

                for (var row = startCell.Row + 1; row < endCell.Row + 1; row++)
                {
                    var propertyIndex = 0;
                    var result = new List<CellData>();
                    for (var columnIndex = startCell.Column; columnIndex <= endCell.Column; columnIndex++)
                    {
                        var pdfCellData = new CellData
                        {
                            PropertyName = _worksheet.Cells[1, columnIndex].Value.ToString(),
                            PropertyValue = _worksheet.Cells[row, columnIndex].Value,
                            PropertyIndex = propertyIndex++
                        };
                        result.Add(pdfCellData);
                    }
                    yield return result;
                }
            }
        }
    }
}
