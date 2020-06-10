using System;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public static class DateTimeExtension
    {
        /// <summary>
        /// Converts the current DateTime instance to Nodatime Instant
        /// </summary>
        /// <param name="date">Datetime instance to be converted</param>
        public static Instant ToInstant(this DateTime date)
        {
            return Instant.FromDateTimeUtc(date);
        }
    }
}
