using System;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetDaily : DbEntityBase
    {
        public Guid TimesheetWeeklyId { get; set; }

        public LocalDateTime DateEntry { get; set; }

        public virtual Timesheet Timesheet { get; set; }
    }
}
