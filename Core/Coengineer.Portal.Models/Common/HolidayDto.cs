using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class HolidayDto
    {
        public Instant Date { get; set; }

        public string Name { get; set; }

        public HolidayType Type { get; set; }
    }
}
