using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiVendorService : IApiClientBase
    {
        Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria);
        Task<Response<VendorDto>> GetVendorAsync(Guid id);
        Task<Response<IdResponseDto>> PatchVendorAsync(
             Guid id,
             VendorPatchDto payload);
        Task<Response<IdResponseDto>> CreateVendorAsync(VendorCreateDto payload);
    }
}
