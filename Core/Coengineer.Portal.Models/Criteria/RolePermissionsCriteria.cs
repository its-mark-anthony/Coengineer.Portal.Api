using System;
using System.Collections.Generic;
using System.Text;

namespace Coengineer.Portal.Models
{
    public class RolePermissionsCriteria : EntityBaseCriteria
    {
        public Guid? RoleId { get; set; }


        public bool IncludeRole { get; set; }

        public bool IncludePermissions { get; set; }
    }
}
