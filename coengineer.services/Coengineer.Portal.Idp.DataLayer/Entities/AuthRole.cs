using Microsoft.AspNetCore.Identity;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class AuthRole : IdentityRole<string>
    {
        public AuthRole(string name)
            : base(name)
        {

        }
    }
}
