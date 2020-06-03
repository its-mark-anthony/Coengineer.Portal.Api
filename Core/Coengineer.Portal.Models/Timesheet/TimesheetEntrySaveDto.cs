using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntrySaveDto
    {
        [PropertyRequired]
        public Guid ReferenceId { get; set; }

        [PropertyRequired]
        public LocalTime TimeIn { get; set; }

        [PropertyRequired]
        public LocalTime TimeOut { get; set; }

        [PropertyRequired]
        public Guid TaskId { get; set; }

        public string Comment { get; set; }
    }
}
