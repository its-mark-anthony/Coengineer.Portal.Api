using System;

namespace Coengineer.Portal.Models
{
    public class ApproversCriteria : ApproversCriteriaDto
    {
        public Guid? UserId { get; set; }

        public bool ActiveUsersOnly { get; set; } = true;
    }
}
