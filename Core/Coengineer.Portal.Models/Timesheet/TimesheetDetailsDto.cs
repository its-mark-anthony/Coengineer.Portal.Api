using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetDetailsDto : TimesheetDto
    {
        public Guid UserId { get; set; }

        public IEnumerable<TimesheetDailyDto> TimesheetDailies { get; set; }

        public IEnumerable<TimesheetApprovalHistoryDto> TimesheetApprovalHistories { get; set; }
    }
}
