using System;

namespace Coengineer.Portal.Models
{
    public class RolePermissionsCriteria : RolePermissionsCriteriaDto
    {
        public Guid? RoleId { get; set; }


        public bool IncludeRole { get; set; }

        public bool IncludePermissions { get; set; }
    }
}
