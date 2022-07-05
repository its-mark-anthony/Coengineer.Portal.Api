using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IVendorService : IEntityServiceBase
    {
        Task<Response<IdResponseDto>> PatchVendorAsync(
            Guid id,
            VendorPatchDto payload);
    }
}
