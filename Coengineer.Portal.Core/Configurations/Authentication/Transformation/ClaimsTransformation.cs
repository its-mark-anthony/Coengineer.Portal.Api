using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace Coengineer.Portal.Core
{
    public class ClaimsTransformation : IClaimsTransformation
    {
        private readonly IUserContext _userContext;

        public ClaimsTransformation()
        {
            _userContext = UserContext.GetInstance();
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
                _userContext.UpdateUserByIdentity(identity);
                await Task.Run(() => _userContext);
            }
            catch
            {
                // Ignore error on transformation
            }
        }
    }
}
