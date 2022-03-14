using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetSaveDailyDto
    {
        public Guid? Id { get; set; }

        [PropertyRequired]
        public Instant DateEntry { get; set; }

        [PropertyObject]
        public IEnumerable<TimesheetSaveEntryDto> TimesheetEntries { get; set; }
    }
}
