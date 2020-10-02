using System;
using System.Data;
using System.IO;
using Coengineer.Portal.Shared;
using NodaTime;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using PdfRpt.Core.Contracts;
using PdfRpt.FluentInterface;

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

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(table.TableName);
                worksheet.Cells[ApiConstants.InitialRowAddress].LoadFromDataTable(table, true);
                using (var range = worksheet.Cells[1, 1, 1, table.Columns.Count])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(1, 217, 217, 217);

                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Double;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }

                for (var row = 2; row <= table.Rows.Count + 1; row++)
                {
                    using (var range = worksheet.Cells[row, 1, row, table.Columns.Count])
                    {
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        if (row % 2 == 0)
                            range.Style.Fill.BackgroundColor.SetColor(1, 242, 242, 242);
                        else
                            range.Style.Fill.BackgroundColor.SetColor(1, 255, 255, 255);

                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }
                }

                using (var stream = new MemoryStream(package.GetAsByteArray()))
                {
                    if (type == FileType.Xlsx)
                        fileBytes = stream.ToArray();
                    else if (type == FileType.Pdf)
                        fileBytes = ConvertToPdf(table.TableName, stream, worksheet);
                }
            }

            return fileBytes;
        }

        public static byte[] ConvertToPdf(string tableName, MemoryStream stream, ExcelWorksheet excelWorksheet)
        {
            var columnList = ExcelUtility.GetColumns(stream, excelWorksheet);

            return new PdfReport()
                .DocumentPreferences(document =>
                {
                    document.RunDirection(PdfRunDirection.LeftToRight);
                    document.Orientation(columnList.Count <= 5 ? PageOrientation.Portrait : PageOrientation.Landscape);
                    document.PageSize(PdfPageSize.A4);
                    document.DocumentMetadata(new DocumentMetadata
                    {
                        Author = ApiConstants.DocumentAuthor,
                        Subject = tableName,
                        Title = tableName
                    });
                    document.Compression(new CompressionSettings
                    {
                        EnableCompression = true,
                        EnableFullCompression = true
                    });
                })
                .DefaultFonts(fonts =>
                {
                    fonts.Size(9);
                    fonts.Color(System.Drawing.Color.Black);
                })
                .PagesFooter(footer =>
                {
                    footer.DefaultFooter(Instant.FromDateTimeOffset(DateTimeOffset.UtcNow).ToString(ApiConstants.DefaultDateFormat, null));
                })
                .PagesHeader(header =>
                {
                    header.CacheHeader(cache: true);
                    header.DefaultHeader(defaultHeader =>
                    {
                        defaultHeader.RunDirection(PdfRunDirection.LeftToRight);
                        defaultHeader.Message(tableName);
                    });
                })
                .MainTableTemplate(template =>
                {
                    template.BasicTemplate(BasicTemplate.ProfessionalTemplate);
                })
                .MainTablePreferences(table =>
                {
                    table.ColumnsWidthsType(TableColumnWidthType.Relative);
                    table.SpacingBefore(10);
                })
                .MainTableDataSource(dataSource =>
                {
                    dataSource.CustomDataSource(() => new ExcelDataReaderDataSource(stream, excelWorksheet));
                })
                .MainTableColumns(columns =>
                {
                    var order = 1;
                    foreach (var columnInfo in columnList)
                    {
                        columns.AddColumn(column =>
                        {
                            column.PropertyName(columnInfo);
                            column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                            column.IsVisible(true);
                            column.Order(order++);
                            column.Width(1);
                            column.HeaderCell(columnInfo);
                        });
                    }
                })
                .MainTableEvents(events =>
                {
                    events.DataSourceIsEmpty(message: ApiConstants.NoDataToDisplay);
                })
                .GenerateAsByteArray();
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
