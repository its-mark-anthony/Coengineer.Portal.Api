using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetDetailsDto : TimesheetDto
    {
        public IEnumerable<TimesheetDailyDto> TimesheetDailies { get; set; }

        public IEnumerable<ApprovalHistoryDto> ApprovalHistories { get; set; }

        public JobSummaryDto JobSummary { get; set; }
    }
}
