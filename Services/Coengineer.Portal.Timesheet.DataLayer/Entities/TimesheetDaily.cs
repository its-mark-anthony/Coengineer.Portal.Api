using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetDaily : DbEntityBase
    {
        public Guid TimesheetId { get; set; }

        public Instant DateEntry { get; set; }

        [NotMapped]
        public decimal TotalHours => (TimesheetEntries == null) ? 0m : TimesheetEntries.Sum(entity => entity.TotalHours);

        public virtual IEnumerable<TimesheetEntry> TimesheetEntries { get; set; }
    }
}
