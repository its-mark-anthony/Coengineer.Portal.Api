using System;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetEntry : DbEntityBase
    {
        public Guid ReferenceId { get; set; }

        public Guid TimesheetDailyId { get; set; }

        public LocalTime TimeIn { get; set; }

        public LocalTime TimeOut { get; set; }

        public Guid TaskId { get; set; }

        public string Comment { get; set; }
    }
}
