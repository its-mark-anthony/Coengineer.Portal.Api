using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyDto : EntityBaseDto
    {
        public Guid ReferenceId { get; set; }

        public Guid TimesheetId { get; set; }

        public LocalDateTime DateEntry { get; set; }
    }
}
