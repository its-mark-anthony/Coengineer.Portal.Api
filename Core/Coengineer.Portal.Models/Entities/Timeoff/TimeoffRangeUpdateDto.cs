using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangeUpdateDto : JobReferenceDto
    {
        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public string Comment { get; set; }
    }
}
