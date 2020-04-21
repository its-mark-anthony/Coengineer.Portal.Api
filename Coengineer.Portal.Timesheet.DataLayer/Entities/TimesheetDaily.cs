using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetDaily : DbEntityBase
    {
        public Guid TimesheetId { get; set; }

        public LocalDateTime DateEntry { get; set; }

        public virtual Timesheet Timesheet { get; set; }

        public virtual IEnumerable<TimesheetEntry> TimesheetEntries { get; set; }
    }
}
