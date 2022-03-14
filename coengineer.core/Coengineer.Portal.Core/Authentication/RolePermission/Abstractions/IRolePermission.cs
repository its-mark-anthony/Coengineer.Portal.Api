using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public interface IRolePermission
    {
        ICollection<PermissionCode> GetPermissions();
    }
}
