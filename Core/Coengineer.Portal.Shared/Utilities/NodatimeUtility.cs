using System;
using System.Collections.Generic;
using System.Linq;
using NodaTime;
using NodaTime.Text;

namespace Coengineer.Portal.Shared
{
    public class NodatimeUtility
    {
        public static Instant ConvertDateStringToInstant(string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString)) return new Instant();

            var pattern = InstantPattern.CreateWithInvariantCulture(ApiConstants.DefaultDateFormat);
            var parsedResult = pattern.Parse(dateString);
            if (!parsedResult.Success)
                throw new ArgumentException($"Invalid OffsetDateString format '{dateString}'.");

            return parsedResult.GetValueOrThrow();
        }

        /// <summary>
        /// Converts the datetime string to Nodatime Instant equivalent
        /// </summary>
        /// <param name="dateTimeString">DateTime string to be converted</param>
        public static Instant ConvertStringToInstant(string dateTimeString)
        {
            if (string.IsNullOrWhiteSpace(dateTimeString)) new Instant();

            var pattern = InstantPattern.CreateWithInvariantCulture(ApiConstants.DefaultDateTimeFormat);
            var parsedResult = pattern.Parse(dateTimeString);
            if (!parsedResult.Success)
            {
                throw new ArgumentException($"Invalid OffsetDateTimeString format '{dateTimeString}'.");
            }
            return parsedResult.GetValueOrThrow();
        }

        /// <summary>
        /// Converts string to Nodatime LocalTime equivalent
        /// </summary>
        /// <param name="timeString">Time string to be converted</param>
        public static LocalTime ConvertStringToLocalTime(string timeString)
        {
            if (string.IsNullOrWhiteSpace(timeString)) return new LocalTime();

            var pattern = LocalTimePattern.CreateWithInvariantCulture(ApiConstants.DefaultTimeFormat);
            var parsedResult = pattern.Parse(timeString);
            if (!parsedResult.Success)
            {
                throw new ArgumentException($"Invalid Localtime format '{timeString}'.");
            }
            return parsedResult.GetValueOrThrow();
        }

        /// <summary>
        /// Get business days count between two dates
        /// </summary>
        /// <param name="dayFrom">Date from</param>
        /// <param name="dayTo">Date to</param>
        /// <param name="holidays">List of company holidates</param>
        public static decimal GetBusinessDays(Instant dayFrom, Instant dayTo, IEnumerable<Instant> holidays = null)
        {
            var dayFromLocalDate = dayFrom.InUtc();
            var dayToLocalDate = dayTo.InUtc();
            var dateDiff = dayTo - dayFrom;
            var fromDayOfWeek = (int)dayFromLocalDate.DayOfWeek;
            var toDayOfWeek = (int)dayToLocalDate.DayOfWeek;
            var difference = 0m;

            difference = (fromDayOfWeek <= toDayOfWeek) ?
                (((dateDiff.Days / ApiConstants.DaysInWeek) * ApiConstants.BusinessDaysInWeek) + Math.Max((Math.Min((toDayOfWeek + 1), 6) - fromDayOfWeek), 0))
                : (((dateDiff.Days / ApiConstants.DaysInWeek) * ApiConstants.BusinessDaysInWeek) + Math.Min((toDayOfWeek + 6) - Math.Min(fromDayOfWeek, 6), 5));

            var affectedHolidayCount = holidays?
                .Select(holiday => holiday.InUtc())
                .Count(holiday => dayFromLocalDate.LocalDateTime <= holiday.LocalDateTime
                    && holiday.LocalDateTime <= dayToLocalDate.LocalDateTime
                    && !(holiday.DayOfWeek == IsoDayOfWeek.Saturday || holiday.DayOfWeek == IsoDayOfWeek.Sunday)) ?? 0;
            difference = difference - affectedHolidayCount;

            return difference;
        }
    }
}
