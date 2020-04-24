using System;
using System.Collections.Generic;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyUpdateDto
    {
        public Guid TimesheetId { get; set; }

        public LocalDateTime DateEntry { get; set; }

        public IEnumerable<TimesheetEntryUpdateDto> TimesheetEntries { get; set; }
    }
}
