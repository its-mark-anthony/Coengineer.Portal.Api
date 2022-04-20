using NodaTime;
using System;

namespace Coengineer.Portal.Shared
{
    public static class InstantExtension
    {
        /// <summary>
        /// Returns the Start Date of intial month
        /// </summary>
        /// <param name="date">Target Date Month</param>
        /// <param name="offsetYear">Offset Year</param>
        /// <param name="offsetMonth">Offset Month</param>
        public static Instant GetCurrentStartDate(this Instant date)
        {
            return Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    date.InUtc().Year,
                    date.InUtc().Month,
                    1,
                    0, 0, 0, new TimeSpan(0, 0, 0)));
        }

        /// <summary>
        /// Returns the intially Start Date of a month offset
        /// </summary>
        /// <param name="date">Target Date Month</param>
        /// <param name="offsetYear">Offset Year</param>
        /// <param name="offsetMonth">Offset Month</param>
        public static Instant GetOffsetStartDate(
            this Instant date, int offsetYear = 0, int offsetMonth = 0)
        {
            return Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    date.InUtc().Year + offsetYear,
                    date.InUtc().Month + offsetMonth,
                    1,
                    0, 0, 0, new TimeSpan(0, 0, 0)));
        }
    }
}
