using System;

namespace Coengineer.Portal.Models
{
    public class UserProjectsCriteria : UserProjectsCriteriaDto
    {
        public Guid? UserId { get; set; }

        public Guid? ProjectId { get; set; }
        
        
        public bool IncludeUser { get; set; }
    }
}
