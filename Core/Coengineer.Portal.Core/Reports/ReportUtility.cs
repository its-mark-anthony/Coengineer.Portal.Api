using System;
using System.Data;
using System.IO;
using ClosedXML.Excel;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ReportUtility
    {
        public static byte[] Export(FileType type, DataTable table)
        {
            if (type == FileType.None || table == null) return null;

            byte[] fileBytes = null;

            if (type == FileType.Csv)
                return ConvertToCsv(table);

            using (var wb = new XLWorkbook())
            {
                using (var memoryStream = new MemoryStream())
                {
                    var workSheet = wb.Worksheets.Add(table);
                    workSheet.Columns().AdjustToContents();
                    wb.SaveAs(memoryStream);

                    if (type == FileType.Xlsx)
                        fileBytes = memoryStream.ToArray();
                }
            }

            return fileBytes;
        }

        public static byte[] ConvertToCsv(DataTable table)
        {
            byte[] fileBytes = null;

            using (var memoryStream = new MemoryStream())
            {
                using (var writer = new StreamWriter(memoryStream))
                {
                    for (int columnIndex = 0; columnIndex < table.Columns.Count; columnIndex++)
                    {
                        writer.Write(table.Columns[columnIndex]);
                        if (columnIndex < table.Columns.Count - 1)
                        {
                            writer.Write(ApiConstants.DelimeterComma);
                        }
                    }
                    writer.Write(writer.NewLine);
                    foreach (DataRow row in table.Rows)
                    {
                        for (int columnIndex = 0; columnIndex < table.Columns.Count; columnIndex++)
                        {
                            if (!Convert.IsDBNull(row[columnIndex]))
                            {
                                string value = row[columnIndex].ToString();
                                if (value.Contains(ApiConstants.DelimeterComma))
                                {
                                    value = String.Format(ApiConstants.CsvProperFormat, value);
                                    writer.Write(value);
                                }
                                else
                                {
                                    writer.Write(row[columnIndex].ToString());
                                }
                            }
                            if (columnIndex < table.Columns.Count - 1)
                            {
                                writer.Write(ApiConstants.DelimeterComma);
                            }
                        }
                        writer.Write(writer.NewLine);
                    }
                    writer.Close();
                }

                fileBytes = memoryStream.ToArray();
            }

            return fileBytes;
        }
    }
}
