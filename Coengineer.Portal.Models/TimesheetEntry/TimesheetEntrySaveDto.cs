using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntrySaveDto
    {
        public Guid ReferenceId { get; set; }

        public LocalTime TimeIn { get; set; }

        public LocalTime TimeOut { get; set; }

        public Guid TaskId { get; set; }

        public string Comment { get; set; }
    }
}
