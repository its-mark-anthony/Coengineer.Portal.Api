using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyCreateDto : EntityBaseDto
    {
        public Guid TimesheetWeeklyId { get; set; }

        public LocalDateTime DateEntry { get; set; }
    }
}
