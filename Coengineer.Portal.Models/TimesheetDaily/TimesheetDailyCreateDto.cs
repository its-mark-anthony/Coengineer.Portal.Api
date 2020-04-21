using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyCreateDto
    {
        public Guid TimesheetId { get; set; }

        public LocalDateTime DateEntry { get; set; }
    }
}
