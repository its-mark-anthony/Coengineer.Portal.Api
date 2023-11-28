using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IVendorService : IEntityServiceBase
    {
        Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria);
        Task<Response<VendorDto>> GetVendorAsync(Guid id);
        Task<Response<IdResponseDto>> PatchVendorAsync(
            Guid id,
            VendorPatchDto payload);
        Task<Response<IdResponseDto>> CreateVendorAsync(VendorCreateDto payload);
    }
}
