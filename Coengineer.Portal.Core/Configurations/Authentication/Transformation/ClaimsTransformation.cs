using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authentication;

namespace Coengineer.Portal.Core
{
    public class ClaimsTransformation : IClaimsTransformation
    {
        private readonly IUserContext _userContext;

        public ClaimsTransformation(IUserContext userContext)
        {
            _userContext = userContext;
        }

        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            await AddUserInfoToContext(principal);
            return principal;
        }

        private async Task AddUserInfoToContext(IPrincipal principal)
        {
            try
            {
                var identity = (ClaimsIdentity)principal.Identity;
                var claims = identity.Claims;

                // Map user context from claims
                _userContext.UserAssignedId = identity.GetClaim(ApiConstants.ClaimUserId).Value;
                _userContext.FirstName = identity.GetClaim(ApiConstants.ClaimGivenName).Value;
                _userContext.LastName = identity.GetClaim(ApiConstants.ClaimSurname).Value;
                _userContext.Email = identity.GetClaim(ApiConstants.ClaimEmail).Value;
                _userContext.MobilePhone = identity.GetClaim(ApiConstants.ClaimMobilePhone).Value;
                await Task.Run(() => _userContext);
            }
            catch
            {
                // Ignore error on transformation
            }
        }
    }
}
