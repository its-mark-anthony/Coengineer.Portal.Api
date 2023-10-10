using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Shared
{
    public class DateOnlyUtility
    {
        /// <summary>
        /// Converts the datetime string to DateTimeOffset Instant equivalent
        /// </summary>
        /// <param name="dateTimeString">DateTime string to be converted</param>
        public static DateTimeOffset ConvertStringToDateTimeOffset(string dateTimeString)
        {
            if (string.IsNullOrWhiteSpace(dateTimeString)) return new DateTimeOffset();
            dateTimeString = dateTimeString.Contains("T") ? dateTimeString : $"{dateTimeString}T00:00:00Z";

            //var pattern = InstantPattern.CreateWithInvariantCulture(ApiConstants.DefaultDateTimeFormat);
            var parsedResult = DateTimeOffset.TryParse(dateTimeString, out var result);
            if (!parsedResult)
                throw new ArgumentException($"Invalid OffsetDateTimeString format '{dateTimeString}'.");

            return result;
        }

        /// <summary>
        /// Converts the datetime string to DateOnly equivalent
        /// </summary>
        /// <param name="dateTimeString">DateTime string to be converted</param>
        public static DateOnly ConvertStringToDateOnly(string dateTimeString)
        {
            return DateOnly.FromDateTime(ConvertStringToDateTimeOffset(dateTimeString).LocalDateTime);
        }

        /// <summary>
        /// Retrieves week range of provided string date
        /// </summary>
        /// <param name="date">Date</param>
        public static DateOnlyRange GetWeekRangeDateOnlyByDate(string date)
        {
            return GetWeekRangeByDate(ConvertStringToDateOnly(date));
        }

        /// <summary>
        /// Retrieves week range of provided date
        /// </summary>
        /// <param name="date">Date</param>
        public static DateOnlyRange GetWeekRangeByDate(DateOnly date)
        {
            var weekRangesInMonth = GetWeeksByMonth(date);
            var weekRange = weekRangesInMonth
                .FirstOrDefault(range => date >= range.StartDate.Value
                    && date <= range.EndDate.Value);

            return weekRange;
        }

        /// <summary>
        /// Retrieves week range within the month based on provided date
        /// </summary>
        /// <param name="targetDate">The target date.</param>
        public static List<DateOnlyRange> GetWeeksByMonth(DateOnly targetDate)
        {
            var monthStartDate = new DateOnly(targetDate.Year, targetDate.Month, 1);
            // Adjust when date is past december.
            var yearOffset = targetDate.Year;
            var monthOffset = targetDate.Month + 1;
            if (monthOffset > 12)
            {
                var remainder = monthOffset % 12;
                monthOffset -= (12 * remainder);
                yearOffset += remainder;
            }

            var monthEndDate = (new DateOnly(yearOffset, monthOffset, 1)).AddDays(-1);
            var daysInMonth = DateTime.DaysInMonth(targetDate.Year, targetDate.Month);
            var weekRanges = new List<DateOnlyRange>();

            var weekRange = new DateOnlyRange();
            var weekStartDate = monthStartDate;
            for (var dayIndex = 0; dayIndex < daysInMonth; ++dayIndex)
            {
                var date = weekStartDate.AddDays(dayIndex);
                if (date == monthEndDate || date.DayOfWeek == DayOfWeek.Sunday)
                {
                    weekRange.StartDate ??= date;
                    weekRange.EndDate = date;
                    weekRanges.Add(weekRange);
                    weekRange = new DateOnlyRange();
                }
                else if (!weekRange.StartDate.HasValue)
                {
                    weekRange.StartDate = date;
                }
            }

            return ChangeStartAndEndWeek(weekRanges);
        }

        public static List<DateOnly> GetYearlyMonthDates(DateOnly? startDate = null, DateOnly? endDate = null)
        {
            startDate ??= new DateOnly(DateTime.Now.Year, 1, 1);
            endDate ??= new DateOnly(DateTime.Now.Year, 12, 31);

            var yearCount = endDate.Value.Year - startDate.Value.Year;

            var months = new List<DateOnly>();
            var lastMonthCount = (yearCount * 12) + endDate.Value.Month - startDate.Value.Month;

            for (int count = 0; count <= lastMonthCount; count++)
                months.Add(startDate.Value.AddMonths(count));

            return months;
        }

        /// <summary>
        /// Change the Start And End Week of a Month if less than 3 days
        /// </summary>
        /// <param name="weekRanges">Week Range of a Month</param>
        /// <returns></returns>
        private static List<DateOnlyRange> ChangeStartAndEndWeek(List<DateOnlyRange> weekRanges)
        {
            var firstWeek = weekRanges.FirstOrDefault();
            if ((firstWeek.EndDate.Value.Day - firstWeek.StartDate.Value.Day) < 3)
            {
                weekRanges = weekRanges
                    .Where(range => range != firstWeek)
                    .ToList();
                weekRanges.FirstOrDefault().StartDate = firstWeek.StartDate;
            }

            var lastWeek = weekRanges.LastOrDefault();
            if ((lastWeek.EndDate.Value.Day - lastWeek.StartDate.Value.Day) < 3)
            {
                weekRanges = weekRanges
                    .Where(range => range != lastWeek)
                    .ToList();
                weekRanges.LastOrDefault().EndDate = lastWeek.EndDate;
            }

            return weekRanges;
        }
    }
}
