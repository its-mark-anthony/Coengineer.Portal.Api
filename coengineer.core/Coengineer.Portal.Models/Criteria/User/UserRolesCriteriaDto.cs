using System;

namespace Coengineer.Portal.Models
{
    public class UserRolesCriteriaDto : BaseFilterCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? RoleId { get; set; }
    }
}
