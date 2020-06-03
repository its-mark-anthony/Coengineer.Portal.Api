using System;
using System.Collections.Generic;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetSaveDailyDto
    {
        public Guid ReferenceId { get; set; }

        //[JsonConverter(typeof(OffsetDateTimeConverter))]
        public Instant DateEntry { get; set; }

        public IEnumerable<TimesheetEntrySaveDto> TimesheetEntries { get; set; }
    }
}
