using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimesheetDaily : DbEntityBase
    {
        public Guid TimesheetId { get; set; }

        public Instant DateEntry { get; set; }

        public virtual ICollection<TimesheetEntry> TimesheetEntries { get; set; }

        public virtual Timesheet Timesheet { get; set; }
    }
}
