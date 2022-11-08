using System;
using System.Collections.Generic;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetSaveDailyDto
    {
        public Guid? Id { get; set; }

        public Instant DateEntry { get; set; }

        public IEnumerable<TimesheetSaveEntryDto> TimesheetEntries { get; set; }
    }
}
