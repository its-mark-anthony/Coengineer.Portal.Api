using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Coengineer.Portal.Document;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ProjectInvoiceReportGenerate : ReportGenerateBase<ReportProjectInvoiceRequestDto, ReportProjectInvoiceResponseDto>, IReportGenerate
    {
        private readonly IApiInvoiceService _apiInvoiceService;
        private readonly IDocumentOperation _documentTemplate;
        private readonly ReportGenerateModel _reportModel;

        public ProjectInvoiceReportGenerate(
            IServiceProvider serviceProvider,
            ReportDetailsDto reportDetails,
            ReportGenerateRequestDto reportRequest)
            : base(serviceProvider, reportDetails, reportRequest)
        {
            _reportModel = new ReportGenerateModel();
            _apiInvoiceService = serviceProvider.GetService(typeof(IApiInvoiceService)) as IApiInvoiceService;
            _documentTemplate = serviceProvider.GetService(typeof(IDocumentOperation)) as IDocumentOperation;
        }

        public async Task BuildHeaderAsync()
        {

        }

        public async Task BuildContentAsync()
        {
            // Adjust template based on model
            ReportDetails.Name = GlobalConstants.ReportNameProjectInvoice;
            ReportDetails.ReportRowGroups ??= new List<ReportRowGroupDto>();
            ReportDetails.ReportFilters ??= new List<ReportFilterDto>();
            ReportDetails.ReportColumns ??= new List<ReportColumnDto>();

            // Get ProjectBudget data
            var procurementResponse = await _apiInvoiceService.GetInvoiceAsync(ReportRequest.InvoiceId);

            // Build data information based on given query
            var flatReportRecords = new List<ReportProjectInvoiceResponseDto>
            {
                GenerateReportResponse(procurementResponse.Data)
            };
            var groupedReportRecords = GenerateGroupRecords(flatReportRecords);
            _reportModel.UpdateDataRecords(groupedReportRecords, procurementResponse.TotalCount);
        }

        public async Task BuildFooterAsync()
        {
        }

        public ReportDetailsDto GetReportDetails()
        {
            return ReportDetails;
        }

        public ReportGenerateModel GetReportGenerateModel()
        {
            return _reportModel;
        }

        public DataTable GetReportDataTable()
        {
            return GenerateDataTable(_reportModel.DataRecords as IEnumerable<ReportProjectInvoiceResponseDto>);
        }

        public IEnumerable<DataTable> GetReportDataTables()
        {
            return new List<DataTable>
            {
                GenerateDataTable(_reportModel.DataRecords as IEnumerable<ReportProjectInvoiceResponseDto>)
            };
        }

        public async Task<string> GetReportGenerateHtml()
        {
            var htmlContent = string.Empty;
            using (Stream template = await _documentTemplate.GetHtmlTemplate(EntityType.Invoice))
            using (StreamReader builder = new(template))
            {
                var invoice = _reportModel.DataRecords.FirstOrDefault() as ReportProjectInvoiceResponseDto;
                htmlContent = builder.ReadToEnd();
                htmlContent = htmlContent.Replace("{{invoice_to}}", invoice.InvoiceTo);
                htmlContent = htmlContent.Replace("{{invoice_to_address}}", invoice.InvoiceToAddress);
                htmlContent = htmlContent.Replace("{{invoice_date}}", invoice.InvoiceDate?.GetDateStringByFormat("{0:dd MMM yyyy}"));
                htmlContent = htmlContent.Replace("{{payment_due}}", invoice.PaymentDue?.GetDateStringByFormat("{0:dd MMM yyyy}"));
                htmlContent = htmlContent.Replace("{{invoice_number}}", invoice.InvoiceNumber);
                htmlContent = htmlContent.Replace("{{order_reference}}", invoice.OrderReference);
                htmlContent = htmlContent.Replace("{{table_line_items}}", ConvertLineItemsToTable(invoice.LineItems));
                htmlContent = htmlContent.Replace("{{sub_total_amount}}", invoice.SubTotalAmount.ToString("0.00"));
                htmlContent = htmlContent.Replace("{{gst_percent}}", invoice.GstPercent.ToString("0.##"));
                htmlContent = htmlContent.Replace("{{total_gst_amount}}", invoice.TotalGSTAmount.ToString("0.00"));
                htmlContent = htmlContent.Replace("{{invoice_total_amount}}", invoice.InvoiceTotalAmount.ToString("0.00"));
            }

            return htmlContent;
        }


        private ReportProjectInvoiceResponseDto GenerateReportResponse(InvoiceDto invoice)
        {
            return new ReportProjectInvoiceResponseDto
            {
                InvoiceTo = invoice.InvoiceTo,
                InvoiceToAddress = invoice.InvoiceTo,
                InvoiceDate = invoice.InvoiceDate,
                PaymentDue = invoice.PaymentDate,
                InvoiceNumber = invoice.InvoiceNo,
                OrderReference = invoice.OrderReference,
                LineItems = invoice.LineItems,
                SubTotalAmount = (invoice.TotalAmount - (invoice.TaxPercent / 100) * invoice.TotalAmount),
                GstPercent = invoice.TaxPercent,
                TotalGSTAmount = (invoice.TaxPercent / 100) * invoice.TotalAmount,
                InvoiceTotalAmount = invoice.TotalAmount,
            };
        }

        private static string ConvertLineItemsToTable(IEnumerable<InvoiceLineItemDto> lineItems)
        {
            StringBuilder content = new StringBuilder();
            // Table Header
            content.AppendFormat("<tr><th>{0}</th><th>{1}</th><th>{2}</th><th>{3}</th></tr>",
                "Description",
                "Quantity",
                "Unit Price",
                "Amount AUD");

            // Table row items
            content.Append("tr");
            foreach (InvoiceLineItemDto item in lineItems)
                content.AppendFormat("<tr><td>{0}</td><td>{1}</td><td>{2}</td><td>{3}</td></tr>",
                    item.Description,
                    item.Quantity.ToString("0.00"),
                    item.UnitPrice.ToString("0.00"),
                    item.Amount.ToString("0.00"));
            content.Append("tr");

            return content.ToString();
        }
    }
}
