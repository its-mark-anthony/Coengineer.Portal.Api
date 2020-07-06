using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Role : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsSystemAdmin { get; set; }

        public virtual IEnumerable<RolePermission> RolePermissions { get; set; }

        public virtual IEnumerable<UserRole> UserRoles { get; set; }
    }
}
