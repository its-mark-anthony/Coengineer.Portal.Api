using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UserModuleApprovalPathsCriteria : EntityBaseCriteria
    {
        public IEnumerable<Guid> ApprovalPathIds { get; set; }

        public bool IncludeUser { get; set; }

        public bool IncludeModule { get; set; }

        public bool IncludeApprovalPath { get; set; }
    }
}
