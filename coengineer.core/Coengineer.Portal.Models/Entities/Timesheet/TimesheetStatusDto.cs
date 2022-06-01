using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetStatusDto
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string MonthYear { get; set; }

        public ICollection<TimesheetWeeklyStatusDto> TimesheetWeeklyStatus { get; set; }
    }

    public class TimesheetWeeklyStatusDto : EntityApprovalBaseDto
    {
        public int WeekNo { get; set; }

        public string Week =>
            $"{DateFrom.GetDateStringByFormat("{0:MMM dd yyyy}")} - {DateTo.GetDateStringByFormat("{0:MMM dd yyyy}")}";

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public decimal BillableHours { get; set; }

        public decimal NonBillableHours { get; set; }
    }
}
