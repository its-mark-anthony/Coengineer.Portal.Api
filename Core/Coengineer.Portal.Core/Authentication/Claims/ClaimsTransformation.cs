using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace Coengineer.Portal.Core
{
    public class ClaimsTransformation : IClaimsTransformation
    {
        private readonly IUserContextService userContextService;

        public ClaimsTransformation(
            IUserContextService userContextService)
        {
            this.userContextService = userContextService;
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

                userContextService.AssignIdentity(identity);
                await Task.Run(() => userContextService);
            }
            catch
            {
                // Ignore error on transformation
            }
        }
    }
}
