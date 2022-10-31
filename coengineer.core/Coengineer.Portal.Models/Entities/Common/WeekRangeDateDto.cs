using NodaTime;

namespace Coengineer.Portal.Models
{
    public class WeekRangeDateDto
    {
        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }
    }
}
