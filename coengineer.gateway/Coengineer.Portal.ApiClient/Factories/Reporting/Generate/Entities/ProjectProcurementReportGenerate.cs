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
    public class ProjectProcurementReportGenerate : ReportGenerateBase<ReportProjectProcurementRequestDto, ReportProjectProcurementResponseDto>, IReportGenerate
    {
        private readonly IApiProcurementService _apiProcurementService;
        private readonly IDocumentOperation _documentTemplate;
        private readonly ReportGenerateModel _reportModel;

        public ProjectProcurementReportGenerate(
            IServiceProvider serviceProvider,
            ReportDetailsDto reportDetails,
            ReportGenerateRequestDto reportRequest)
            : base(serviceProvider, reportDetails, reportRequest)
        {
            _reportModel = new ReportGenerateModel();
            _apiProcurementService = serviceProvider.GetService(typeof(IApiProcurementService)) as IApiProcurementService;
            _documentTemplate = serviceProvider.GetService(typeof(IDocumentOperation)) as IDocumentOperation;
        }

        public async Task BuildHeaderAsync()
        {

        }

        public async Task BuildContentAsync()
        {
            // Adjust template based on model
            ReportDetails.Name = GlobalConstants.ReportNameProjectProcurement;
            ReportDetails.ReportRowGroups ??= new List<ReportRowGroupDto>();
            ReportDetails.ReportFilters ??= new List<ReportFilterDto>();
            ReportDetails.ReportColumns ??= new List<ReportColumnDto>();

            // Get ProjectBudget data
            var procurementResponse = await _apiProcurementService.GetProcurementAsync(ReportRequest.ProcurementId);

            // Build data information based on given query
            var flatReportRecords = new List<ReportProjectProcurementResponseDto>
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
            return GenerateDataTable(_reportModel.DataRecords as IEnumerable<ReportProjectProcurementResponseDto>);
        }

        public IEnumerable<DataTable> GetReportDataTables()
        {
            return new List<DataTable>
            {
                GenerateDataTable(_reportModel.DataRecords as IEnumerable<ReportProjectProcurementResponseDto>)
            };
        }

        public async Task<string> GetReportGenerateHtml()
        {
            var htmlContent = string.Empty;
            using (Stream template = await _documentTemplate.GetHtmlTemplate(EntityType.Procurement))
            using (StreamReader builder = new(template))
            {
                var procurements = _reportModel.DataRecords.FirstOrDefault() as ReportProjectProcurementResponseDto;
                htmlContent = builder.ReadToEnd();
                htmlContent = htmlContent.Replace("{{vendor_name}}", procurements.Vendor.Name);
                htmlContent = htmlContent.Replace("{{vendor_supplier_reference}}", procurements.Vendor.SupplierReference);
                htmlContent = htmlContent.Replace("{{vendor_street}}", procurements.Vendor.Address.Street);
                htmlContent = htmlContent.Replace("{{vendor_city}}", procurements.Vendor.Address.City);
                htmlContent = htmlContent.Replace("{{vendor_state}}", procurements.Vendor.Address.State);
                htmlContent = htmlContent.Replace("{{vendor_postalCode}}", procurements.Vendor.Address.PostalCode);
                htmlContent = htmlContent.Replace("{{vendor_country}}", procurements.Vendor.Address.Country);
                htmlContent = htmlContent.Replace("{{purchase_order_date}}", procurements.OrderDate.Value.GetDateStringByFormat("{0:dd MMM yyyy}"));
                htmlContent = htmlContent.Replace("{{delivery_date}}", procurements.DeliveryDate.Value.GetDateStringByFormat("{0:dd MMM yyyy}"));
                htmlContent = htmlContent.Replace("{{order_no}}", procurements.OrderNo);
                htmlContent = htmlContent.Replace("{{reference}}", procurements.Description);
                htmlContent = htmlContent.Replace("{{table_line_items}}", ConvertLineItemsToTable(procurements.LineItems));
                htmlContent = htmlContent.Replace("{{sub_total_amount}}", procurements.SubTotalAmount.ToString("#,##0.00"));
                htmlContent = htmlContent.Replace("{{gst_percent}}", procurements.GSTPercent.ToString("0.##"));
                htmlContent = htmlContent.Replace("{{total_gst_amount}}", procurements.TotalGSTAmount.ToString("#,##0.00"));
                htmlContent = htmlContent.Replace("{{order_total_amount}}", procurements.OrderTotalAmount.ToString("#,##0.00"));
                htmlContent = htmlContent.Replace("{{delivery_to_name}}", procurements.Delivery.ContactUserName);
                htmlContent = htmlContent.Replace("{{delivery_to_company}}", procurements.Delivery.ContactUserName);
                htmlContent = htmlContent.Replace("{{delivery_to_street}}", procurements.Delivery.Address.Street);
                htmlContent = htmlContent.Replace("{{delivery_to_city}}", procurements.Delivery.Address.City);
                htmlContent = htmlContent.Replace("{{delivery_to_state}}", procurements.Delivery.Address.State);
                htmlContent = htmlContent.Replace("{{delivery_to_postalcode}}", procurements.Delivery.Address.PostalCode);
                htmlContent = htmlContent.Replace("{{delivery_to_country}}", procurements.Delivery.Address.Country);
                htmlContent = htmlContent.Replace("{{delivery_contact_name}}", procurements.Delivery.ContactUserName);
                htmlContent = htmlContent.Replace("{{delivery_contact_number}}", procurements.Delivery.ContactPhone);
                htmlContent = htmlContent.Replace("{{delivery_instructions}}", procurements.Delivery.Instructions);
            }

            return htmlContent;
        }

        private ReportProjectProcurementResponseDto GenerateReportResponse(ProcurementDto procurement)
        {
            return new ReportProjectProcurementResponseDto
            {
                OrderNo = procurement.OrderNo,
                OrderDate = procurement.OrderDate,
                DeliveryDate = procurement.DeliveryDate,
                Description = procurement.Description,
                Delivery = procurement.Delivery,
                Vendor = procurement.Vendor,
                GSTPercent = procurement.IsApplyGst ? procurement.TaxPercent : 0M,
                LineItems = procurement.LineItems,
                SubTotalAmount = procurement.TotalItemAmount,
                TotalGSTAmount = procurement.IsApplyGst ?
                    (procurement.TotalItemAmount - (procurement.TaxPercent / 100) * procurement.TotalItemAmount) : 0M,
                OrderTotalAmount = procurement.TotalAmount
            };
        }

        private static string ConvertLineItemsToTable(IEnumerable<ProcurementLineItemDto> lineItems)
        {
            StringBuilder content = new StringBuilder();
            // Table Header
            content.AppendFormat("<tr><th class=\"description\">{0}</th><th class=\"quantity\">{1}</th><th class=\"price\">{2}</th><th class=\"amount\">{3}</th></tr>",
                "Description",
                "Quantity",
                "Unit Price",
                "Amount AUD");

            // Table row items
            foreach (ProcurementLineItemDto item in lineItems)
                content.AppendFormat("<tr><td class=\"description\">{0}</td><td class=\"quantity\">{1}</td><td class=\"price\">{2}</td><td class=\"amount\">{3}</td></tr>",
                    item.Description,
                    item.Quantity.ToString("0.00"),
                    item.UnitPrice.ToString("#,##0.00"),
                    item.TotalAmount.ToString("#,##0.00"));

            return content.ToString();
        }
    }
}
