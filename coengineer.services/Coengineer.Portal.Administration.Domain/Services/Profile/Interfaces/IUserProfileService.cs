using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IUserProfileService : IEntityServiceBase
    {
        Task<Response<UserDetailsDto>> GetUserProfileAsync();

        Task<Response<IdResponseDto>> PatchUserProfileAsync(Guid id, UserPatchDto payload);
    }
}
