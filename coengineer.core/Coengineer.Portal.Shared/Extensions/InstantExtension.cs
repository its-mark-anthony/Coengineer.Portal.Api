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
        /// Returns the Date without time
        /// </summary>
        /// <param name="date">Target Date Month</param>
        public static Instant GetDateNoTime(this Instant date)
        {
            return Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    date.InUtc().Year,
                    date.InUtc().Month,
                    date.InUtc().Day,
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
            var year = date.InUtc().Year + offsetYear;
            var month = date.InUtc().Month + offsetMonth;

            // Adjust when date is past december.
            if (month > 12)
            {
                var remainder = month % 12;
                month -= (12 * remainder);
                year += remainder;
            }

            return Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    year,
                    month,
                    1,
                    0, 0, 0, new TimeSpan(0, 0, 0)));
        }

        /// <summary>
        /// Returns the offset date
        /// </summary>
        /// <param name="date">Target Date Month</param>
        /// <param name="offsetYear">Offset Year</param>
        /// <param name="offsetMonth">Offset Month</param>
        public static Instant GetOffset(
            this Instant date, int offsetYear = 0, int offsetMonth = 0, int offsetDay = 0)
        {
            var year = date.InUtc().Year + offsetYear;
            var month = date.InUtc().Month + offsetMonth;
            var day = date.InUtc().Day;

            // Adjust when date is past december.
            if (month > 12)
            {
                var remainder = month % 12;
                month -= (12 * remainder);
                year += remainder;
            }

            return Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    year,
                    month,
                    day,
                    0, 0, 0, new TimeSpan(0, 0, 0)).AddDays(offsetDay));
        }

        /// <summary>
        /// Returns the Month-Year of the Date
        /// </summary>s
        /// <param name="date">Target Date Month</param>
        public static string GetMonthYearFormat(this Instant date)
        {
            return String.Format("{0:MMM-yy}", date);
        }

        /// <summary>
        /// Returns the Month-Year of the Date
        /// </summary>s
        /// <param name="date">Target Date Month</param>
        public static string GetDateStringByFormat(this Instant date, string dateFormat)
        {
            return String.Format(dateFormat, date);
        }

        /// <summary>
        /// Returns the Date
        /// </summary>s
        /// <param name="date">Target Date Month</param>
        public static DateOnly ToDateOnly(this Instant date)
        {
            return DateOnly.FromDateTime(
                new DateTimeOffset(
                    date.InUtc().Year,
                    date.InUtc().Month,
                    date.InUtc().Day,
                    0, 0, 0, new TimeSpan(0, 0, 0)).Date);
        }
    }
}
