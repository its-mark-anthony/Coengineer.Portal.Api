using Coengineer.Portal.Core;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetEntry : DbEntityBase
    {
        public int TimesheetDailyId { get; set; }
        public string TimeIn { get; set; }
        public string TimeOut { get; set; }
        public int ProjectId { get; set; }
        public string Comment { get; set; }
    }
}
