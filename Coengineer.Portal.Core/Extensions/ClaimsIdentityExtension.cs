using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace Coengineer.Portal.Core
{
    public static class ClaimsIdentityExtension
    {
        /// <summary>
        /// Gets the first claim with matching type.
        /// </summary>
        public static Claim GetClaim(this ClaimsIdentity claimIdentity, string claimType)
        {
            return claimIdentity.Claims.FirstOrDefault(entity => entity.Type == claimType);
        }

        /// <summary>
        /// Gets all claims with matching type.
        /// </summary>
        public static IEnumerable<Claim> GetClaims(this ClaimsIdentity claimIdentity, string claimType)
        {
            return claimIdentity.Claims.Where(entity => entity.Type == claimType);
        }
    }
}
