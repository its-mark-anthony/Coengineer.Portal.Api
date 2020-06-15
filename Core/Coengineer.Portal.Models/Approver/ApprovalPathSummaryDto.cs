using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathSummaryDto
    {
        public int ApprovalOrderNumber { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }
    }
}
