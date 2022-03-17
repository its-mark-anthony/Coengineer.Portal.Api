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
            Guid id,
            Request<ProjectClientPurchaseOrderCriteria> request);

        Task<Response<ProjectClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId);

        Task<Response<ProjectClientPurchaseOrderDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ProjectClientPurchaseOrderCreateDto createPayload);

        Task<Response<ProjectClientPurchaseOrderDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ProjectClientPurchaseOrderUpdateDto updatePayload);

        Task<Response<ProjectClientPurchaseOrderDto>> DeleteClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId);

        Task<Response<List<ProjectClientContractDto>>> GetClientContractAsync(
            Guid id,
            Request<ProjectClientContractCriteria> request);

        Task<Response<ProjectClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId);

        Task<Response<ProjectClientContractDto>> CreateClientContractAsync(
            Guid id,
            ProjectClientContractCreateDto createPayload);

        Task<Response<ProjectClientContractDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ProjectClientContractUpdateDto updatePayload);

        Task<Response<ProjectClientContractDto>> DeleteClientContractAsync(
            Guid id,
            Guid contractId);
            

    }
}
