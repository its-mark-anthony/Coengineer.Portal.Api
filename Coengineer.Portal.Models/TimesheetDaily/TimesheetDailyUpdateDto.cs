using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyUpdateDto
    {
        public Guid TimesheetId { get; set; }

        public LocalDateTime DateEntry { get; set; }
    }
}
