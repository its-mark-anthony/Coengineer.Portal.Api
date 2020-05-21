using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetProcessEntryDto : EntityBaseDto
    {
        public IEnumerable<TimesheetDailyDto> TimesheetDailies { get; set; }
    }
}
