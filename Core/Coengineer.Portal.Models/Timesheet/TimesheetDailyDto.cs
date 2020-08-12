using System.Collections.Generic;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyDto : EntityBaseDto
    {
        public Instant DateEntry { get; set; }

        public decimal TotalHours { get; set; }

        public IEnumerable<TimesheetEntryDto> TimesheetEntries { get; set; }
    }
}
