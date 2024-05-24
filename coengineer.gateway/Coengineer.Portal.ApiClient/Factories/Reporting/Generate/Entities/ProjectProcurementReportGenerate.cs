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
    public class ProjectProcurementReportGenerate(
        IServiceProvider serviceProvider,
        ReportDetailsDto reportDetails,
        ReportGenerateRequestDto reportRequest) : ReportGenerateBase<ReportProjectProcurementRequestDto, ReportProjectProcurementResponseDto>(serviceProvider, reportDetails, reportRequest), IReportGenerate
    {
        private readonly IApiProcurementService _apiProcurementService = serviceProvider.GetService(typeof(IApiProcurementService)) as IApiProcurementService;
        private readonly IApiAttachmentService _apiAttachmentService = serviceProvider.GetService(typeof(IApiAttachmentService)) as IApiAttachmentService;
        private readonly IApiCompanyService _apiCompanyService = serviceProvider.GetService(typeof(IApiCompanyService)) as IApiCompanyService;
        private readonly IDocumentOperation _documentTemplate = serviceProvider.GetService(typeof(IDocumentOperation)) as IDocumentOperation;
        private readonly IUserContext _userContext = serviceProvider.GetService(typeof(IUserContext)) as IUserContext;

        private readonly ReportGenerateModel _reportModel = new();
        private readonly DocumentSettingModel _documentSettings = new();

        public async Task BuildHeaderAsync()
        {
            var themeSettingResponse = await _apiCompanyService.GetCompanySettingThemeAsync(_userContext.CompanyId);

            _documentSettings.NoteBackgroundColor = themeSettingResponse.Data?.InvoiceTemplateColor ?? _documentSettings.NoteBackgroundColor;
        }

        public async Task BuildContentAsync()
        {
            // Adjust template based on model
            ReportDetails.Name = GlobalConstants.ReportNameProjectProcurement;
            ReportDetails.ReportRowGroups ??= new List<ReportRowGroupDto>();
            ReportDetails.ReportFilters ??= new List<ReportFilterDto>();
            ReportDetails.ReportColumns ??= new List<ReportColumnDto>();

            ReportDetails.ReportColumns = [
                new ReportColumnDto { FieldName = "OrderNo", DisplayName = "Order No", DataType = DataType.String, DisplayOrder = 1 },
                new ReportColumnDto { FieldName = "Project", DisplayName = "Project", DataType = DataType.String, DisplayOrder = 2 },
                new ReportColumnDto { FieldName = "TotalAmount", DisplayName = "Total Amount", DataType = DataType.String, DisplayOrder = 3 },
                new ReportColumnDto { FieldName = "TotalGST", DisplayName = "Total GST", DataType = DataType.String, DisplayOrder = 4 },
                new ReportColumnDto { FieldName = "OrderDate", DisplayName = "Order Date", DataType = DataType.Date, DisplayOrder = 5 },
                new ReportColumnDto { FieldName = "DeliveryDate", DisplayName = "Delivery Date", DataType = DataType.Date, DisplayOrder = 6 },
                new ReportColumnDto { FieldName = "Description", DisplayName = "Description", DataType = DataType.String, DisplayOrder = 7 },
                new ReportColumnDto { FieldName = "SupplierName", DisplayName = "Supplier Name", DataType = DataType.String, DisplayOrder = 8 },
                new ReportColumnDto { FieldName = "Status", DisplayName = "Status", DataType = DataType.String, DisplayOrder = 9 }
                ];

            // Get ProjectBudget data
            if (ReportRequest.ProcurementId.HasValue)
            {
                var procurementResponse = await _apiProcurementService.GetProcurementAsync(ReportRequest.ProcurementId.Value);
                var attachmentResponse = await _apiAttachmentService.GetAttachmentsAsync(new AttachmentsCriteriaDto()
                {
                    EntityId = procurementResponse.Data?.Project?.CompanyId,
                    EntityType = AttachmentEntityType.CompanyLogo
                });
                var attachmentData = attachmentResponse.Succeeded ? attachmentResponse.Data?.FirstOrDefault() : null;

                // Build data information based on given query
                var flatReportRecords = new List<ReportProjectProcurementResponseDto> {
                    GenerateReportResponse(procurementResponse.Data, attachmentData)
                };
                var groupedReportRecords = GenerateGroupRecords(flatReportRecords);

                _reportModel.UpdateDataRecords(groupedReportRecords, procurementResponse.TotalCount);
                ReportDetails.Name = $"{GlobalConstants.ProcurementPO}_{procurementResponse.Data.Vendor.Name}";
            }
            else
            {
                var procurementResponse = await _apiProcurementService.GetProcurementsAsync(new ProcurementsCriteriaDto
                {
                    Statuses = ReportRequest.Statuses,
                    ProjectName = ReportRequest.ProjectName,
                    ProjectCode = ReportRequest.ProjectCode,
                    OrderNo = ReportRequest.OrderNo,
                    Description = ReportRequest.Description,
                    SupplierName = ReportRequest.SupplierName,
                    Period = ReportRequest.Period,
                    EntityType = ReportRequest.EntityType,
                    EntityId = ReportRequest.EntityId,
                    ProcurementStatuses = ReportRequest.ProcurementStatus != null ? [ReportRequest.ProcurementStatus.Value] : null,
                    Paging = ReportRequest.Paging,
                    Sorting = ReportRequest.Sorting
                });

                // Build data information based on given query
                var flatReportRecords = procurementResponse.Data.Select(d => GenerateReportResponse(d, null)).ToList();

                _reportModel.UpdateDataRecords(flatReportRecords, procurementResponse.TotalCount);
                ReportDetails.Name = $"{GlobalConstants.ProcurementPO}_listing";
            }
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
            return GenerateDataTable(_reportModel.DataRecords as IEnumerable<ReportProjectProcurementResponseDto>);
        }

        public IEnumerable<DataTable> GetReportDataTables()
        {
            return [GenerateDataTable(_reportModel.DataRecords as IEnumerable<ReportProjectProcurementResponseDto>)];
        }

        public async Task<string> GetReportGenerateHtml(bool IsForPreview = false)
        {

            var htmlContent = string.Empty;
            using (Stream template = await _documentTemplate.GetHtmlTemplate(EntityType.Procurement))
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
                    var procurements = _reportModel.DataRecords.FirstOrDefault() as ReportProjectProcurementResponseDto;
                    var companyLogoData = string.IsNullOrEmpty(procurements.CompanyLogo?.Content) ?
                        $"<h1> Your Logo here </h1>" :
                        $"<img id=\"company-logo\" class=\"company-logo\" src=\"data:image/png;base64,{procurements.CompanyLogo.Content}\" alt=\"Company Logo\" />";

                    htmlContent = htmlContent.Replace("{{company_logo}}", companyLogoData);
                    htmlContent = htmlContent.Replace("{{vendor_name}}", procurements.Vendor?.Name);
                    htmlContent = htmlContent.Replace("{{vendor_supplier_reference}}", procurements.Vendor?.SupplierReference);
                    htmlContent = htmlContent.Replace("{{vendor_street}}", procurements.Vendor?.Address?.Street);
                    htmlContent = htmlContent.Replace("{{vendor_city}}", procurements.Vendor?.Address?.City);
                    htmlContent = htmlContent.Replace("{{vendor_state}}", procurements.Vendor?.Address?.State);
                    htmlContent = htmlContent.Replace("{{vendor_postalCode}}", procurements.Vendor?.Address?.PostalCode);
                    htmlContent = htmlContent.Replace("{{vendor_country}}", procurements.Vendor?.Address?.Country);
                    htmlContent = htmlContent.Replace("{{purchase_order_date}}", procurements.OrderDate.Value.GetDateStringByFormat("{0:dd MMM yyyy}"));
                    htmlContent = htmlContent.Replace("{{delivery_date}}", procurements.DeliveryDate.Value.GetDateStringByFormat("{0:dd MMM yyyy}"));
                    htmlContent = htmlContent.Replace("{{order_no}}", procurements.OrderNo);
                    htmlContent = htmlContent.Replace("{{reference}}", procurements.Description);
                    htmlContent = htmlContent.Replace("{{table_line_items}}", ConvertLineItemsToTable(procurements.LineItems, procurements.Currency.Code));
                    htmlContent = htmlContent.Replace("{{sub_total_amount}}", procurements.SubTotalAmount.ToString("N3"));
                    htmlContent = htmlContent.Replace("{{gst_percent}}", procurements.GSTPercent.ToString("0.##"));
                    htmlContent = htmlContent.Replace("{{total_gst_amount}}", procurements.TotalGSTAmount.ToString("N3"));
                    htmlContent = htmlContent.Replace("{{order_total_amount}}", procurements.OrderTotalAmount.ToString("N3"));
                    htmlContent = htmlContent.Replace("{{currency_code}}", procurements.Currency?.Code);
                    htmlContent = htmlContent.Replace("{{delivery_to_street}}", procurements.Contact?.Address?.Street);
                    htmlContent = htmlContent.Replace("{{delivery_to_city}}", procurements.Contact?.Address?.City);
                    htmlContent = htmlContent.Replace("{{delivery_to_state}}", procurements.Contact?.Address?.State);
                    htmlContent = htmlContent.Replace("{{delivery_to_postalcode}}", procurements.Contact?.Address?.PostalCode);
                    htmlContent = htmlContent.Replace("{{delivery_to_country}}", procurements.Contact?.Address?.Country);
                    htmlContent = htmlContent.Replace("{{delivery_contact_name}}", procurements.Contact?.Name);
                    htmlContent = htmlContent.Replace("{{delivery_contact_number}}", procurements.Contact?.PhoneNumber);
                    htmlContent = htmlContent.Replace("{{delivery_instructions}}", procurements.Contact?.Instruction);
                }
            }
            return htmlContent;
        }

        private ReportProjectProcurementResponseDto GenerateReportResponse(ProcurementDto procurement, AttachmentDto companyLogo)
        {
            return new ReportProjectProcurementResponseDto
            {
                CompanyLogo = companyLogo,
                Project = procurement.Project.Name,
                OrderNo = procurement.OrderNo,
                OrderDate = procurement.OrderDate,
                DeliveryDate = procurement.DeliveryDate,
                Description = procurement.Description,
                Contact = procurement.Contact,
                Vendor = procurement.Vendor,
                GSTPercent = procurement.IsApplyGst ? procurement.TaxPercent : 0M,
                LineItems = procurement.LineItems,
                SubTotalAmount = procurement.TotalItemAmount,
                TotalGSTAmount = procurement.TotalGST,
                OrderTotalAmount = procurement.TotalAmount,
                Currency = procurement.Currency,
                TotalAmount = $"{procurement.Currency.Code} {procurement.TotalAmount:N3}",
                TotalGST = $"{procurement.Currency.Code} {procurement.TotalGST:N3}",
                SupplierName = procurement.Vendor.Name,
                Status = procurement.ProcurementStatus == ProcurementStatus.Billed ? "Billed" :
                    procurement.ApprovalStatus.ToFormattedString()
            };
        }

        private static string ConvertLineItemsToTable(IEnumerable<ProcurementLineItemDto> lineItems, string currencyCode)
        {
            StringBuilder content = new StringBuilder();
            // Table Header
            content.AppendFormat("<tr><th class=\"description\">{0}</th><th class=\"quantity\">{1}</th><th class=\"price\">{2}</th><th class=\"amount\">{3}</th></tr>",
                "Description",
                "Quantity",
                "Unit Price",
                $"Amount {currencyCode}");

            // Table row items
            foreach (ProcurementLineItemDto item in lineItems)
                content.AppendFormat("<tr><td class=\"description\">{0}</td><td class=\"quantity\">{1}</td><td class=\"price\">{2}</td><td class=\"amount\">{3}</td></tr>",
                    item.DisplayedItem,
                    item.Quantity.ToString("F3"),
                    item.UnitPrice.ToString("N3"),
                    item.TotalAmount.ToString("N3"));

            return content.ToString();
        }
    }
}
