using Coengineer.Portal.Document;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public class ProjectInvoiceReportGenerate(
        IServiceProvider serviceProvider,
        ReportDetailsDto reportDetails,
        ReportGenerateRequestDto reportRequest) : ReportGenerateBase<ReportProjectInvoiceRequestDto, ReportProjectInvoiceResponseDto>(serviceProvider, reportDetails, reportRequest), IReportGenerate
    {
        private readonly IApiInvoiceService _apiInvoiceService = serviceProvider.GetService(typeof(IApiInvoiceService)) as IApiInvoiceService;
        private readonly IApiAttachmentService _apiAttachmentService = serviceProvider.GetService(typeof(IApiAttachmentService)) as IApiAttachmentService;
        private readonly IApiCompanyService _apiCompanyService = serviceProvider.GetService(typeof(IApiCompanyService)) as IApiCompanyService;
        private readonly IDocumentOperation _documentTemplate = serviceProvider.GetService(typeof(IDocumentOperation)) as IDocumentOperation;
        private readonly IUserContext _userContext = serviceProvider.GetService(typeof(IUserContext)) as IUserContext;

        private readonly ReportGenerateModel _reportModel = new ReportGenerateModel();
        private readonly DocumentSettingModel _documentSettings = new();

        public async Task BuildHeaderAsync()
        {
            var themeSettingResponse = await _apiCompanyService.GetCompanySettingThemeAsync(_userContext.CompanyId);

            _documentSettings.NoteBackgroundColor = themeSettingResponse.Data?.InvoiceTemplateColor ??
                _documentSettings.NoteBackgroundColor;
        }

        public async Task BuildContentAsync()
        {
            // Adjust template based on model
            ReportDetails.Name = GlobalConstants.ReportNameProjectInvoice;
            ReportDetails.ReportRowGroups ??= new List<ReportRowGroupDto>();
            ReportDetails.ReportFilters ??= new List<ReportFilterDto>();
            ReportDetails.ReportColumns ??= new List<ReportColumnDto>();

            // Get Invoice data
            var invoiceResponse = await _apiInvoiceService.GetInvoiceAsync(ReportRequest.InvoiceId);
            var attachmentResponse = await _apiAttachmentService.GetAttachmentsAsync(new AttachmentsCriteriaDto()
            {
                EntityId = invoiceResponse.Data?.Project?.CompanyId,
                EntityType = AttachmentEntityType.CompanyLogo
            });

            var attachmentData = attachmentResponse.Succeeded ? attachmentResponse.Data?.FirstOrDefault() : null;

            // Build data information based on given query
            var flatReportRecords = new List<ReportProjectInvoiceResponseDto>
            {
                GenerateReportResponse(invoiceResponse.Data, attachmentData)
            };
            var groupedReportRecords = GenerateGroupRecords(flatReportRecords);
            _reportModel.UpdateDataRecords(groupedReportRecords, invoiceResponse.TotalCount);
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

        public async Task<string> GetReportGenerateHtml(bool IsForPreview = false)
        {
            var htmlContent = string.Empty;
            using (Stream template = await _documentTemplate.GetHtmlTemplate(EntityType.Invoice))
            using (StreamReader builder = new(template))
            {
                htmlContent = builder.ReadToEnd();

                // Color Theme Settings
                htmlContent = htmlContent.Replace("{{td_note_bg_color}}", _documentSettings.NoteBackgroundColor);
                htmlContent = htmlContent.Replace("{{td_note_txt_color}}", _documentSettings.NoteTextColor);
                if (IsForPreview)
                {
                    var attachmentResponse = await _apiAttachmentService.GetAttachmentsAsync(new AttachmentsCriteriaDto()
                    {
                        EntityId = _userContext.CompanyId,
                        EntityType = AttachmentEntityType.CompanyLogo
                    });
                    var logo = attachmentResponse.Data?.FirstOrDefault();
                    var companyLogoData = string.IsNullOrEmpty(logo?.Content) ?
                        $"<h1> Your Logo here </h1>" :
                        $"<img id=\"company-logo\" class=\"company-logo\" src=\"data:image/png;base64,{logo.Content}\" alt=\"Company Logo\" />";

                    htmlContent = htmlContent.Replace("{{company_logo}}", companyLogoData);
                }
                else
                {
                    // Company Logo
                    var invoice = _reportModel.DataRecords.FirstOrDefault() as ReportProjectInvoiceResponseDto;
                    var companyLogoData = string.IsNullOrEmpty(invoice.CompanyLogo?.Content) ?
                        $"<h1> Your Logo here </h1>" :
                        $"<img id=\"company-logo\" class=\"company-logo\" src=\"data:image/png;base64,{invoice.CompanyLogo.Content}\" alt=\"Company Logo\" />";

                    htmlContent = htmlContent.Replace("{{company_logo}}", companyLogoData);
                    htmlContent = htmlContent.Replace("{{invoice_date}}", invoice.InvoiceDate?.GetDateStringByFormat("{0:dd MMM yyyy}"));
                    htmlContent = htmlContent.Replace("{{payment_due}}", invoice.PaymentDue?.GetDateStringByFormat("{0:dd MMM yyyy}"));
                    htmlContent = htmlContent.Replace("{{invoice_number}}", invoice.InvoiceNumber);
                    htmlContent = htmlContent.Replace("{{order_reference}}", invoice.OrderReference);
                    htmlContent = htmlContent.Replace("{{table_line_items}}", ConvertLineItemsToTable(invoice.LineItems));
                    htmlContent = htmlContent.Replace("{{sub_total_amount}}", invoice.SubTotalAmount.ToString("#,##0.00"));
                    htmlContent = htmlContent.Replace("{{gst_percent}}", invoice.GstPercent.ToString("0.##"));
                    htmlContent = htmlContent.Replace("{{total_gst_amount}}", invoice.TotalGSTAmount.ToString("#,##0.00"));
                    htmlContent = htmlContent.Replace("{{invoice_total_amount}}", invoice.InvoiceTotalAmount.ToString("#,##0.00"));

                    var invoiceTo = $"<p>{invoice.InvoiceTo}</p>";
                    if (invoice.Vendor != null)
                    {
                        invoiceTo = $"<span><br />{invoice.Vendor?.Name}</span>" +
                            $"<span><br />{invoice.Vendor?.Address?.Street}</span>" +
                            $"<span><br />{invoice.Vendor?.Address?.City} {invoice.Vendor?.Address?.State} </span>" +
                            $"<span><br />{invoice.Vendor?.Address?.Country} {invoice.Vendor?.Address?.PostalCode}</span>";
                    }
                    htmlContent = htmlContent.Replace("{{invoice_to}}", invoiceTo);

                    var paymentTo = $"{invoice.InvoiceTo}";
                    if (invoice.Vendor != null)
                    {
                        paymentTo = $"<span>{invoice.Vendor?.Name}</span>" +
                            $"<span><br />{invoice.Vendor?.Address?.Street} {invoice.Vendor?.Address?.City} {invoice.Vendor?.Address?.State}</span>" +
                            $"<span><br />{invoice.Vendor?.Address?.Country} {invoice.Vendor?.Address?.PostalCode}</span>";
                    }
                    htmlContent = htmlContent.Replace("{{payment_to}}", paymentTo);
                }
            }
            return htmlContent;
        }


        private static ReportProjectInvoiceResponseDto GenerateReportResponse(InvoiceDto invoice, AttachmentDto companyLogo)
        {
            return new ReportProjectInvoiceResponseDto
            {
                CompanyLogo = companyLogo,
                InvoiceTo = invoice.InvoiceTo,
                InvoiceDate = invoice.InvoiceDate,
                PaymentDue = invoice.PaymentDate,
                InvoiceNumber = invoice.InvoiceNo,
                OrderReference = invoice.OrderReference,
                LineItems = invoice.LineItems,
                SubTotalAmount = invoice.InvoiceAmount,
                GstPercent = invoice.TaxPercent,
                TotalGSTAmount = invoice.TotalGSTAmount,
                InvoiceTotalAmount = invoice.TotalAmountWithGST,
                Vendor = invoice.Vendor,
            };
        }

        private static string ConvertLineItemsToTable(IEnumerable<InvoiceLineItemDto> lineItems)
        {
            StringBuilder content = new StringBuilder();
            // Table Header
            content.AppendFormat("<tr><th class=\"description\">{0}</th><th class=\"quantity\">{1}</th><th class=\"price\">{2}</th><th class=\"amount\">{3}</th></tr>",
                "Description",
                "Quantity",
                "Unit Price",
                "Amount AUD");

            // Table row items
            foreach (InvoiceLineItemDto item in lineItems)
            {
                // Label 
                if (!string.IsNullOrEmpty(item.Label))
                    content.AppendFormat("<tr><td class=\"description\">{0}<br></td><td></td><td></td><td></td><tr>", item.Label);

                content.AppendFormat("<tr><td class=\"description\">{0}</td>", item.DisplayedItem);
                content.AppendFormat("<td class=\"quantity\">{0}</td><td class=\"price\">{1}</td><td class=\"amount\">{2}</td></tr>",
                    item.Quantity.ToString("0.00"),
                    "$ " + item.UnitPrice.ToString("#,##0.00"),
                    "$ " + item.Amount.ToString("#,##0.00"));
            }
            return content.ToString();
        }
    }
}
