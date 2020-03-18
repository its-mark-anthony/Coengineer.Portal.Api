using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDailyDto : EntityBaseDto
    {
        public int TimesheetWeeklyId { get; set; }
        public LocalDateTime DateEntry { get; set; }
    }
}
