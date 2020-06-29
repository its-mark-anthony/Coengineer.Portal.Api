using NodaTime;

namespace Coengineer.Portal.Core
{
    public static class InstantExtension
    {
        public static IsoDayOfWeek DayOfWeek(this Instant date)
        {
            if (date == null) return IsoDayOfWeek.None;
            return date.InUtc().DayOfWeek;
        }
    }
}
