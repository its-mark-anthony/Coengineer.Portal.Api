using System;
using System.Collections.Generic;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyDto : EntityBaseDto
    {
        public Guid TimesheetId { get; set; }

        public LocalDateTime DateEntry { get; set; }

        public IEnumerable<TimesheetEntryDto> TimesheetEntries { get; set; }
    }
}
