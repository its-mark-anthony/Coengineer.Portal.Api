using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetSaveDailyDto
    {
        [PropertyRequired]
        public Guid ReferenceId { get; set; }

        [PropertyRequired]
        public Instant DateEntry { get; set; }

        [PropertyObject]
        public IEnumerable<TimesheetEntrySaveDto> TimesheetEntries { get; set; }
    }
}
