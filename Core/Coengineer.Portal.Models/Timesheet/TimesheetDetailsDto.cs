using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class TimesheetDetailsDto : TimesheetDto
    {
        public decimal TotalHours { get => TimesheetDailies.Sum(entity => entity.TotalHours); }

        public int ApprovalSequenceNumber { get; set; }

        public IEnumerable<TimesheetApprovalHistoryDto> TimesheetApprovalHistories { get; set; }

        public IEnumerable<TimesheetDailyDetailsDto> TimesheetDailies { get; set; }
    }
}
