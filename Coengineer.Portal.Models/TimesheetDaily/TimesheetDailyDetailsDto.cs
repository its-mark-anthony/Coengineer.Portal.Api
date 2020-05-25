using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyDetailsDto : TimesheetDailyDto
    {
        public decimal TotalHours { get => TimesheetEntries.Sum(entity => entity.TotalHours); }

        public IEnumerable<TimesheetEntryDetailsDto> TimesheetEntries { get; set; }
    }
}
