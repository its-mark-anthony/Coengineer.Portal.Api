using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathsCriteria : EntityBaseCriteria
    {
        public IEnumerable<Guid> Ids { get; set; }

        public bool IncludeApprovalPathItems { get; set; }

        public bool IncludeUser { get; set; }

        public bool SortApprovalItems { get; set; }
    }
}
