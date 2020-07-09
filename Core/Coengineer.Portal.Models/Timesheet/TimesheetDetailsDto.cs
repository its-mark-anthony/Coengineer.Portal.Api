using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimesheetDetailsDto : TimesheetDto
    {
        public decimal TotalHours { get => TimesheetDailies.Sum(entity => entity.TotalHours); }

        public decimal TimeoffDuration { get; set; }

        public decimal TotalWorkHours { get => Math.Max((TotalHours), 0); }

        public int ApprovalSequenceNumber { get; set; }

        public PendingApproverType PendingApprover { get; set; } = PendingApproverType.None;

        public IEnumerable<TimesheetApprovalHistoryDto> TimesheetApprovalHistories { get; set; }

        public IEnumerable<TimesheetDailyDetailsDto> TimesheetDailies { get; set; }
    }
}
