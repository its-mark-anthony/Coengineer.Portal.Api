using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectClientEngagementService : IApiClientBase
    {
        Task<Response<List<ProjectClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            Guid id,
            ProjectClientPurchaseOrderCriteriaDto criteria);

        Task<Response<ProjectClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId);

        Task<Response<IdResponseDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ProjectClientPurchaseOrderCreateDto createPayload);

        Task<Response<IdResponseDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ProjectClientPurchaseOrderUpdateDto updatePayload);

        Task<Response<bool>> DeleteClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId);

        Task<Response<List<ProjectClientContractDto>>> GetClientContractAsync(
            Guid id,
            ProjectClientContractCriteriaDto criteria);

        Task<Response<ProjectClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId);

        Task<Response<IdResponseDto>> CreateClientContractAsync(
            Guid id,
            ProjectClientContractCreateDto createPayload);

        Task<Response<IdResponseDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ProjectClientContractUpdateDto updatePayload);

        Task<Response<bool>> DeleteClientContractAsync(
            Guid id,
            Guid contractId);

        Task<Response<List<AttachmentDto>>> DeleteAttachmentsAsync(
            Guid entityId,
            EntityType entityType);
    }
}
