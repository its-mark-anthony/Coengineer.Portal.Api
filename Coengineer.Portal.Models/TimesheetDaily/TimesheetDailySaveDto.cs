using System;
using System.Collections.Generic;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailySaveDto
    {
        public Guid ReferenceId { get; set; }

        public LocalDateTime DateEntry { get; set; }

        public IEnumerable<TimesheetEntrySaveDto> TimesheetEntries { get; set; }
    }
}
