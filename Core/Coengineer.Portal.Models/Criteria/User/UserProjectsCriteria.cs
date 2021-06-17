using System;

namespace Coengineer.Portal.Models
{
    public class UserProjectsCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? ProjectId { get; set; }
        
        
        public bool IncludeUser { get; set; }
    }
}
