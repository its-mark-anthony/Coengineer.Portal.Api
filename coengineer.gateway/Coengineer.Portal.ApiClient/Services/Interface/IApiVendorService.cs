using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiVendorService : IApiClientBase
    {
        Task<Response<IdResponseDto>> PatchVendorAsync(
             Guid id,
             VendorPatchDto payload);
    }
}
