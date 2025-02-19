using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IInvoiceService : IEntityServiceBase
    {
        Task<Response<List<InvoiceDto>>> GetInvoicesAsync(InvoicesCriteriaDto criteria);
        Task<Response<List<InvoiceDetailSummaryDto>>> GetInvoiceByIdsAsync(List<Guid> ids);

        Task<Response<InvoiceDto>> GetInvoiceAsync(Guid id, bool downloadAttachment = true);

        Task<Response<IdResponseDto>> CreateInvoiceAsync(InvoiceCreateDto createPayload);

        Task<Response<IdResponseDto>> UpdateInvoiceAsync(
            Guid id,
            InvoiceUpdateDto updatePayload);

        Task<Response<IdResponseDto>> PatchInvoiceAsync(
            Guid id,
            InvoicePatchDto payload);

        Task<Response<IdResponseDto>> RaiseInvoiceAsync(Guid id);

        /// <summary>
        /// Deletes the Invoice by Id (Soft Delete)
        /// </summary>
        /// <param name="id">Id of the Invoice</param>
        Task<Response<IdResponseDto>> DeleteInvoiceAsync(Guid id);

        Task<Response<List<InvoiceLineItemDto>>> GetInvoiceLineItemsAsync(Guid invoiceId);

        Task<Response<InvoiceLineItemDto>> GetInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId);

        Task<Response<IdResponseDto>> CreateInvoiceLineItemAsync(
            Guid invoiceId,
            InvoiceLineItemSaveDto payload);

        Task<Response<IdResponseDto>> UpdateInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId,
            InvoiceLineItemSaveDto payload);

        Task<Response<IdResponseDto>> PatchInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId,
            InvoiceLineItemPatchDto payload);

        Task<Response<bool>> DeleteInvoiceLineItemAsync(Guid id);

        Task<Response<AttachmentDto>> GetInvoiceAttachmentsByZipAsync(Guid id);

        Task<Response<InvoiceDetailSummaryDto>> GetInvoiceDetailSummaryAsync(Guid id);

        Task<Response<EntityThresholdDto>> CheckInvoiceThresholdAsync(Guid id);

        /// <summary>
        /// Splits the invoice and its items
        /// </summary>
        /// <param name="id">The id of the entity invoice.</param>
        /// <param name="payload">Payload to create the entity.</param>
        Task<Response<IdResponseDto>> SplitInvoiceAsync(Guid id, InvoiceSplitSaveDto payload);
    }
}
