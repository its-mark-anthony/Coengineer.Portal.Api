using Microsoft.AspNetCore.Identity;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class ApplicationRole : IdentityRole<string>
    {
        public ApplicationRole(string name)
            : base(name)
        {

        }
    }
}
