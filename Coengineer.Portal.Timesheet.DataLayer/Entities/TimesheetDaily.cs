using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetDaily : DbEntityBase
    {
        public int TimesheetWeeklyId { get; set; }
        public LocalDateTime DateEntry { get; set; }
    }
}
