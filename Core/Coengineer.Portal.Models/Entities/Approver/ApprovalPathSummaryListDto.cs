using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathSummaryListDto
    {
        public IEnumerable<ApprovalPathSummaryDto> ApprovalPathSummaries { get; set; }

        public ApprovalStatus? Status { get; set; }
    }
}
