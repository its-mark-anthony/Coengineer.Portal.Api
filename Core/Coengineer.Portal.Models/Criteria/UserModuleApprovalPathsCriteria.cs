using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UserModuleApprovalPathsCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? ModuleId { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> ApprovalPathIds { get; set; }


        public bool IncludeUser { get; set; }

        public bool IncludeModule { get; set; }

        public bool IncludeApprovalPath { get; set; }

        public bool IncludeApprovalPathItems { get; set; }

        
        public bool SortApprovalPathItems { get; set; }
    }
}
