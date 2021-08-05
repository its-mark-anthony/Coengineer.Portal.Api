using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetDetailsDto : TimesheetDto, IJobSummaryEntity
    {
        public IEnumerable<TimesheetDailyDto> TimesheetDailies { get; set; }

        public JobSummaryDto JobSummary { get; set; }

        public ApprovalProcessorDto ApprovalProcessor { get; set; }
    }
}
