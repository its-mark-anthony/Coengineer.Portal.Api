using System;

namespace Coengineer.Portal.Models
{
    public class ApproversCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public bool IncludeUser { get; set; }
    }
}
