using System;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntryDto : EntityBaseDto
    {
        public Guid TimesheetDailyId { get; set; }

        public string TimeIn { get; set; }

        public string TimeOut { get; set; }

        public Guid TaskId { get; set; }

        public string Comment { get; set; }

        public TimesheetDailyDto TimesheetDaily { get; set; }
    }
}
