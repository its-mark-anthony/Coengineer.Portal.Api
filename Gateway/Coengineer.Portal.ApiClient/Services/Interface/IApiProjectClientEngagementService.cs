using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectClientEngagementService : IApiClientBase
    {
        Task<Response<List<ClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCriteriaDto criteria);

        Task<Response<ClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId);

        Task<Response<ClientPurchaseOrderDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCreateDto createPayload);

        Task<Response<ClientPurchaseOrderDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ClientPurchaseOrderUpdateDto updatePayload);

        Task<Response<ClientPurchaseOrderDto>> DeleteClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId);

        Task<Response<List<ClientContractDto>>> GetClientContractAsync(
            Guid id,
            ClientContractCriteriaDto criteria);

        Task<Response<ClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId);

        Task<Response<ClientContractDto>> CreateClientContractAsync(
            Guid id,
            ClientContractCreateDto createPayload);

        Task<Response<ClientContractDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ClientContractUpdateDto updatePayload);

        Task<Response<ClientContractDto>> DeleteClientContractAsync(
            Guid id,
            Guid contractId);

        Task<Response<List<AttachmentDto>>> DeleteAttachmentsAsync(
            Guid entityId,
            EntityType entityType,
            IEnumerable<AttachmentRequestDto> attachmentSaveList = null);
    }
}
