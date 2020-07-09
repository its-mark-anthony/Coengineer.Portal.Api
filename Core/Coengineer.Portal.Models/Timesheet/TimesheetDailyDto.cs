using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyDto : EntityBaseDto
    {
        public Guid TimesheetId { get; set; }

        public Instant DateEntry { get; set; }
    }
}
