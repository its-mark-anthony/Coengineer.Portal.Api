using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiDeliveryService : IApiClientBase
    {
        Task<Response<IdResponseDto>> PatchDeliveryAsync(
             Guid id,
             DeliveryPatchDto payload);
    }
}
