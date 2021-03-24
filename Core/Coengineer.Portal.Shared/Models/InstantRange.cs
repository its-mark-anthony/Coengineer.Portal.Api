using NodaTime;

namespace Coengineer.Portal.Shared
{
    public class InstantRange
    {
        public Instant? MinDate { get; set; }

        public Instant? MaxDate { get; set; }
    }
}
