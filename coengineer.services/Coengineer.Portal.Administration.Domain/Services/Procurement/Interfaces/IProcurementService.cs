using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IProcurementService : IEntityServiceBase
    {
        Task<Response<List<ProcurementDto>>> GetProcurementsAsync(ProcurementsCriteriaDto criteria);

        Task<Response<ProcurementDto>> GetProcurementAsync(Guid id, bool downloadAttachment = true);

        Task<Response<IdResponseDto>> CreateProcurementAsync(ProcurementCreateDto payload);

        Task<Response<IdResponseDto>> UpdateProcurementAsync(Guid id, ProcurementUpdateDto payload);

        Task<Response<IdResponseDto>> PatchProcurementAsync(Guid id, ProcurementPatchDto payload);

        Task<Response<IdResponseDto>> CloneProcurementAsync(Guid id);

        Task<Response<List<ProcurementLineItemDto>>> GetProcurementLineItemsAsync(Guid procurementId);

        Task<Response<ProcurementLineItemDto>> GetProcurementLineItemAsync(Guid procurementId, Guid lineItemId);

        Task<Response<IdResponseDto>> CreateProcurementLineItemAsync(Guid procurementId, ProcurementLineItemSaveDto payload);

        Task<Response<IdResponseDto>> UpdateProcurementLineItemAsync(Guid procurementId, Guid lineItemId, ProcurementLineItemSaveDto payload);

        Task<Response<IdResponseDto>> PatchProcurementLineItemAsync(Guid procurementId, Guid lineItemId, ProcurementLineItemPatchDto payload);

        Task<Response<bool>> DeleteProcurementLineItemAsync(Guid procurementId, Guid id);

        Task<Response<AttachmentDto>> GetProcurementAttachmentsByZipAsync(Guid id);

        Task<Response<ProcurementDetailSummaryDto>> GetProcurementDetailSummaryAsync(Guid id);

        Task<Response<List<ProcurementVendorInvoiceDto>>> GetProcurementVendorInvoicesAsync(Guid id);

        Task<Response<IdsResponseDto>> UploadProcurementVendorInvoiceAsync(Guid id, ProcurementVendorInvoiceUploadDto payload);

        Task<Response<IdResponseDto>> RemoveProcurementVendorInvoiceAsync(Guid id, Guid invoiceId);

        Task<Response<AttachmentDto>> GetProcurementVendorInvoiceFileAsync(Guid id, Guid invoiceId);

        Task<Response<AttachmentDto>> GetProcurementVendorInvoicesByZipAsync(Guid id);
    }
}
