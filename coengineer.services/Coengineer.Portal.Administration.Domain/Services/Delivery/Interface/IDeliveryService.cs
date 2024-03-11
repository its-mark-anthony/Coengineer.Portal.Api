using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IDeliveryService : IEntityServiceBase
    {
        Task<Response<List<DeliveryDto>>> GetDeliveriesAsync(DeliveryCriteriaDto criteria);
        Task<Response<DeliveryDto>> GetDeliveryAsync(Guid id);
        Task<Response<IdResponseDto>> PatchDeliveryAsync(Guid id, DeliveryPatchDto payload);
        Task<Response<IdResponseDto>> CreateDeliveryAsync(DeliveryCreateDto payload);
    }
}
