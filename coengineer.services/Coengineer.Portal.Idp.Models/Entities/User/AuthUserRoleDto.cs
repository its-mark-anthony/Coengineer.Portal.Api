using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Idp.Models
{
    public class AuthUserRoleDto
    {
        public string UserId { get; set; }

        public ICollection<string> RoleIds { get; set; }
    }
}
