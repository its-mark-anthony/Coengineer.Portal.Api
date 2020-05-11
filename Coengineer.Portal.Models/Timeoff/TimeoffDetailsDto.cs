using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffDetailsDto : TimeoffDto
    {
        public int Duration { get; }

        public IEnumerable<TimeoffApprovalHistoryDto> TimesheetApprovalHistories { get; set; }
    }
}
