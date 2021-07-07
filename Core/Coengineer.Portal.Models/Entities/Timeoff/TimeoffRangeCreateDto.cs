using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangeCreateDto : JobReferenceDto
    {
        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public string Comment { get; set; }
    }
}
