using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffDetailsDto : TimeoffDto
    {
        public IEnumerable<ApprovalHistoryDto> ApprovalHistories { get; set; }

        public JobSummaryDto JobSummary { get; set; }
    }
}
