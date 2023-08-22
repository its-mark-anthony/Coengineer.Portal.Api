using System.Collections.Generic;

namespace Coengineer.Portal.Idp.Models
{
    public class AuthUserRoleCreateDto
    {
        public IEnumerable<string> Roles { get; set; }
    }
}
