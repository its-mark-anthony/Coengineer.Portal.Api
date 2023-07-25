using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiUserProfileService : IApiClientBase
    {
        Task<Response<UserDetailsDto>> GetUserProfileAsync();

        Task<Response<IdResponseDto>> PatchUserProfileAsync(UserPatchDto payload);
    }
}
