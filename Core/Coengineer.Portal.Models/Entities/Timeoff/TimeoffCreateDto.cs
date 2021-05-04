using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffCreateDto : JobReferenceDto
    {
        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public string Comment { get; set; }
    }
}
