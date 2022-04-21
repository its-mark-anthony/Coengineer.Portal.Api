using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;


namespace Coengineer.Portal.Administration.Domain
{
    public interface IClientEngagementService : IEntityServiceBase
    {
        Task<Response<List<ProjectClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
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
            

    }
}
