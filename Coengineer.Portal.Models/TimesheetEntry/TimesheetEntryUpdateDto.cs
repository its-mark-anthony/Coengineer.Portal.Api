using System;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntryUpdateDto : EntityBaseDto
    {
        public Guid TimesheetDailyId { get; set; }

        public string TimeIn { get; set; }

        public string TimeOut { get; set; }

        public Guid ProjectId { get; set; }

        public string Comment { get; set; }
    }
}
