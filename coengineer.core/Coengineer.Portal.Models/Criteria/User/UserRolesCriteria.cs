using System;

namespace Coengineer.Portal.Models
{
    public class UserRolesCriteria : UserRolesCriteriaDto
    {
        public Guid? UserId { get; set; }

        public Guid? RoleId { get; set; }


        public bool IncludeUser { get; set; }

        public bool IncludeRole { get; set; }
    }
}
