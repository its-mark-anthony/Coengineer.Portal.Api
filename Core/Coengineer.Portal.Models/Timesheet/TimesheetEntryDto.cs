using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntryDto : EntityBaseDto
    {
        public Guid TimesheetDailyId { get; set; }

        public Guid ReferenceId { get; set; }

        public LocalTime TimeIn { get; set; }

        public LocalTime TimeOut { get; set; }

        public Guid TaskId { get; set; }

        public string Comment { get; set; }
    }
}
