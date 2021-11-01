using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;


namespace Coengineer.Portal.Project.Domain
{
    public interface IClientEngagementService : IEntityServiceBase
    {
        Task<Response<List<ClientPurchaseOrderDto>>> GetClientPurchaseOrdersAsync(
            Guid id,
            Request<ClientPurchaseOrderCriteria> request);

        Task<Response<ClientPurchaseOrderDto>> GetClientPurchaseOrdersAsync(
            Guid id,
            Guid purchaseOrderId);

        Task<Response<ClientPurchaseOrderDto>> CreateClientPurchaseOrdersAsync(
            Guid id,
            ClientPurchaseOrderCreateDto createPayload);

        Task<Response<ClientPurchaseOrderDto>> UpdateClientPurchaseOrdersAsync(
            Guid id,
            Guid purchaseOrderId,
            ClientPurchaseOrderUpdateDto updatePayload);

        Task<Response<List<ClientContractDto>>> GetClientContractsAsync(
            Guid id,
            Request<ClientContractCriteria> request);

        Task<Response<ClientContractDto>> GetClientContractsAsync(
            Guid id,
            Guid contractId);

        Task<Response<ClientContractDto>> CreateClientContractsAsync(
            Guid id,
            ClientContractCreateDto createPayload);

        Task<Response<ClientContractDto>> UpdateClientContractsAsync(
            Guid id,
            Guid contractId,
            ClientContractUpdateDto updatePayload);

    }
}
