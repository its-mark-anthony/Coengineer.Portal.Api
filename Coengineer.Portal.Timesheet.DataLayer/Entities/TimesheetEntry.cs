using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetEntry : DbEntityBase
    {
        public Guid TimesheetDailyId { get; set; }

        public string TimeIn { get; set; }

        public string TimeOut { get; set; }

        public Guid TaskId { get; set; }

        public string Comment { get; set; }

        public virtual TimesheetDaily TimesheetDaily { get; set; }
    }
}
