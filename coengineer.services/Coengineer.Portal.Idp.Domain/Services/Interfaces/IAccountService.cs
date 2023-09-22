using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Idp.Domain
{
    public interface IAccountService : IEntityServiceBase, IRootService
    {
        Task<Response<AuthUserDto>> CreateUserAsync(AuthUserRequestDto userRequest);

        Task<Response<LoginDto>> LoginAsync(LoginRequestDto loginRequest);

        Task<Response<AuthIdentityResultDto>> LogoutAsync();

        Task<Response<bool>> GenerateConfirmEmailAsync(GenerateConfirmEmailRequestDto request);

        Task<Response<AuthIdentityResultDto>> ConfirmEmailAsync(ConfirmEmailRequestDto request);

        Task<Response<bool>> GenerateResetPasswordEmailAsync(GenerateResetPasswordEmailRequestDto request);

        Task<Response<AuthIdentityResultDto>> ResetPasswordAsync(ResetPasswordRequestDto request);

        object GenerateTokenByUserInfo(AuthUser userInfo, IList<Claim> userClaims);

        Task<IList<Claim>> GetUserClaimsAsync(AuthUser userInfo, Guid? companyId);
    }
}
