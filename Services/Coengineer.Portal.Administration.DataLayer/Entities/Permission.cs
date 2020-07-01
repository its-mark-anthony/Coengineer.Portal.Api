using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Permission : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public PermissionCode Code { get; set; }

        public virtual IEnumerable<RolePermission> RolePermissions { get; set; }
    }
}
