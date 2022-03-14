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
        Task<Response<List<ClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            Guid id,
            Request<ClientPurchaseOrderCriteria> request);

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
            Request<ClientContractCriteria> request);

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
            

    }
}
