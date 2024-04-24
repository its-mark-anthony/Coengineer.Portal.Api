using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Coengineer.Portal.Shared;
using iText.Html2pdf;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace Coengineer.Portal.Core
{
    public class ExportUtility
    {
        /// <summary>
        /// Exports file to csv equivalent
        /// </summary>
        /// <param name="table">Datatable to be exported</param>
        public static byte[] ExportCsv(DataTable table)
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
                                writer.Write(row[columnIndex].ToString().ConvertToSafeCsvFormat());

                            if (columnIndex < table.Columns.Count - 1)
                                writer.Write(ApiConstants.DelimeterComma);
                        }
                        writer.Write(writer.NewLine);
                    }
                    writer.Close();
                }

                fileBytes = memoryStream.ToArray();
            }
            return fileBytes;
        }

        /// <summary>
        /// Export the datatable to excel equivalent
        /// </summary>
        /// <param name="table">Datatable to be exported</param>
        public static byte[] ExportExcel(DataTable table)
        {
            byte[] fileBytes = null;

            ExcelPackage.LicenseContext = LicenseContext.Commercial;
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
                            range.Style.Fill.BackgroundColor.SetColor(1, 255, 255, 255);
                        else
                            range.Style.Fill.BackgroundColor.SetColor(1, 242, 242, 242);

                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }
                }
                worksheet.Cells.AutoFitColumns();

                using (var stream = new MemoryStream(package.GetAsByteArray()))
                {
                    fileBytes = stream.ToArray();
                }
            }
            return fileBytes;
        }

        /// <summary>
        /// Export the datatables to excel equivalent
        /// </summary>
        /// <param name="tables">Datatables to be exported</param>
        public static byte[] ExportExcel(IEnumerable<DataTable> tables)
        {
            byte[] fileBytes = null;

            ExcelPackage.LicenseContext = LicenseContext.Commercial;
            using (var package = new ExcelPackage())
            {
                foreach (var table in tables)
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
                                range.Style.Fill.BackgroundColor.SetColor(1, 255, 255, 255);
                            else
                                range.Style.Fill.BackgroundColor.SetColor(1, 242, 242, 242);

                            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        }
                    }
                    worksheet.Cells.AutoFitColumns();
                }
                using (var stream = new MemoryStream(package.GetAsByteArray()))
                {
                    fileBytes = stream.ToArray();
                }
            }
            return fileBytes;
        }


        /// <summary>
        /// Exports file to pdf equivalent
        /// </summary>
        /// <param name="table">Datatable to be exported</param>
        public static byte[] ExportPdf(DataTable table)
        {
            byte[] fileBytes = null;

            using (var memoryStream = new MemoryStream())
            {
                memoryStream.Position = 0;

                using (var pdfWriter = new PdfWriter(memoryStream))
                {
                    using var pdfDocument = new PdfDocument(pdfWriter);
                    pdfDocument.SetCloseWriter(true);
                    pdfDocument.SetCloseReader(true);
                    pdfDocument.SetFlushUnusedObjects(true);

                    iText.Layout.Document document = new(pdfDocument);
                    Table tempTable = new Table(table.Columns.Count).SetAutoLayout();

                    for (int columnIndex = 0; columnIndex < table.Columns.Count; columnIndex++)
                    {
                        tempTable.AddHeaderCell(new Cell().Add(new Paragraph(table.Columns[columnIndex].ColumnName)));
                    }

                    foreach (DataRow row in table.Rows)
                    {
                        for (int columnIndex = 0; columnIndex < table.Columns.Count; columnIndex++)
                        {
                            tempTable.AddCell(
                                new Cell()
                                .Add(new Paragraph(row[columnIndex].ToString())));
                        }
                    }
                    document.Add(tempTable);
                    document.Close();
                }
                fileBytes = memoryStream.ToArray();
            }
            return fileBytes;
        }

        /// <summary>
        /// Exports file to pdf equivalent via html content
        /// </summary>
        /// <param name="htmlContent">HTML content to be exported</param>
        public static byte[] ExportPdf(string htmlContent)
        {
            byte[] fileBytes = null;

            using (var memoryStream = new MemoryStream())
            {
                memoryStream.Position = 0;

                using (var pdfWriter = new PdfWriter(memoryStream))
                {
                    using var pdfDocument = new PdfDocument(pdfWriter);
                    pdfDocument.SetCloseWriter(true);
                    pdfDocument.SetCloseReader(true);
                    pdfDocument.SetFlushUnusedObjects(true);
                    pdfDocument.SetDefaultPageSize(iText.Kernel.Geom.PageSize.A4);

                    // Apply the assets files to the Convertion of PDF (css,img, etc...)
                    ConverterProperties properties = new ConverterProperties();
                    properties.SetBaseUri(AppDomain.CurrentDomain.BaseDirectory);

                    // Convert the html string to pdf with the properties applied
                    HtmlConverter.ConvertToPdf(htmlContent, pdfDocument, properties);
                }
                fileBytes = memoryStream.ToArray();
            }

            return fileBytes;
        }
    }
}
