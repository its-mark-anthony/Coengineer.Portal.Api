using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiDeliveryService : IApiClientBase
    {
        Task<Response<List<DeliveryDto>>> GetDeliveriesAsync(DeliveryCriteriaDto criteria);
        Task<Response<DeliveryDto>> GetDeliveryAsync(Guid id);
        Task<Response<IdResponseDto>> PatchDeliveryAsync(Guid id, DeliveryPatchDto payload);
        Task<Response<IdResponseDto>> CreateDeliveryAsync(DeliveryCreateDto payload);
    }
}
