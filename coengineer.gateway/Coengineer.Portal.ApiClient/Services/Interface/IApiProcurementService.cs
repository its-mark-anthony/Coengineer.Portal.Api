using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProcurementService : IApiClientBase
    {
        Task<Response<List<ProcurementDto>>> GetProcurementsAsync(ProcurementsCriteriaDto criteria);
        Task<Response<List<ProcurementDetailSummaryDto>>> GetProcurementSummariesAsync(ProcurementsCriteriaDto criteria);

        Task<Response<ProcurementDto>> GetProcurementAsync(Guid id);

        Task<Response<IdResponseDto>> CreateProcurementAsync(ProcurementCreateDto payload);

        Task<Response<IdResponseDto>> UpdateProcurementAsync(Guid id, ProcurementUpdateDto payload);

        Task<Response<IdResponseDto>> PatchProcurementAsync(Guid id, ProcurementPatchDto payload);

        Task<Response<IdResponseDto>> CloneProcurementAsync(Guid id);

        Task<Response<List<ProcurementLineItemDto>>> GetProcurementLineItemsAsync(Guid procurementId);

        Task<Response<ProcurementLineItemDto>> GetProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId);

        Task<Response<IdResponseDto>> CreateProcurementLineItemAsync(
            Guid procurementId,
            ProcurementLineItemSaveDto payload);

        Task<Response<IdResponseDto>> UpdateProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId,
            ProcurementLineItemSaveDto payload);

        Task<Response<IdResponseDto>> PatchProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId,
            ProcurementLineItemPatchDto payload);

        Task<Response<bool>> DeleteProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId);

        Task<Response<JobSummaryDto>> ExportAsync(ReportExportRequestDto payload);

        Task<Response<AttachmentDto>> ExportPreviewAsync(ReportExportRequestDto payload);

        Task<Response<AttachmentDto>> GetProcurementPreviewAsync(Guid id);

        Task<Response<AttachmentDto>> GetProcurementAttachmentsByZipAsync(Guid id);

        Task<Response<ProcurementDetailSummaryDto>> GetProcurementDetailSummaryAsync(Guid id);

        Task<Response<List<ProcurementVendorInvoiceDto>>> GetProcurementInvoiceVendorsAsync(Guid id);

        Task<Response<IdsResponseDto>> UploadProcurementInvoiceVendorAsync(Guid id, AttachmentRequestsDto payload);

        Task<Response<IdResponseDto>> RemoveProcurementInvoiceVendorAsync(Guid id, Guid invoiceId);

        Task<Response<AttachmentDto>> GetProcurementVendorInvoiceFileAsync(Guid id, Guid invoiceId);

        Task<Response<AttachmentDto>> GetProcurementVendorInvoicesByZipAsync(Guid id);

        #region Docket
        Task<Response<List<ProcurementDocketDto>>> GetProcurementDocketsAsync(Guid id);

        Task<Response<IdsResponseDto>> UploadProcurementDocketAsync(Guid id, AttachmentRequestsDto payload);

        Task<Response<IdResponseDto>> RemoveProcurementDocketAsync(Guid id, Guid docketId);

        Task<Response<AttachmentDto>> GetProcurementDocketFileAsync(Guid id, Guid docketId);

        Task<Response<AttachmentDto>> GetProcurementDocketsByZipAsync(Guid id);
        #endregion

        #region Invoice
        Task<Response<List<ProcurementInvoiceDto>>> GetProcurementInvoicesAsync(Guid id);

        Task<Response<IdsResponseDto>> UploadProcurementInvoiceAsync(Guid id, AttachmentRequestsDto payload);

        Task<Response<IdResponseDto>> RemoveProcurementInvoiceAsync(Guid id, Guid invoiceId);

        Task<Response<AttachmentDto>> GetProcurementInvoiceFileAsync(Guid id, Guid invoiceId);

        Task<Response<AttachmentDto>> GetProcurementInvoicesByZipAsync(Guid id);
        #endregion
    }
}
