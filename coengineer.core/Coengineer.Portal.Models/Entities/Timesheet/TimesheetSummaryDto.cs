using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetSummaryDto
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string MonthYear { get; set; }

        public ICollection<TimesheetWeekSummaryDto> TimesheetWeekly { get; set; }
    }

    public class TimesheetWeekSummaryDto
    {
        public string Week => NodatimeUtility.ConvertToDateString(DateFrom);

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public ApprovalStatus Status { get; set; }
    }
}
