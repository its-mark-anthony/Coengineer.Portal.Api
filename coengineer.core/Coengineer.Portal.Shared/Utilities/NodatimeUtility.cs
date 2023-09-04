using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NodaTime;
using NodaTime.Text;

namespace Coengineer.Portal.Shared
{
    public class NodatimeUtility
    {
        /// <summary>
        /// Converts the datetime string to Nodatime Instant equivalent
        /// </summary>
        /// <param name="dateTimeString">DateTime string to be converted</param>
        public static Instant ConvertStringToInstant(string dateTimeString)
        {
            if (string.IsNullOrWhiteSpace(dateTimeString)) return new Instant();
            dateTimeString = dateTimeString.Contains("T") ? dateTimeString: $"{dateTimeString}T00:00:00Z";

            var pattern = InstantPattern.CreateWithInvariantCulture(ApiConstants.DefaultDateTimeFormat);
            var parsedResult = pattern.Parse(dateTimeString);
            if (!parsedResult.Success)
                throw new ArgumentException($"Invalid OffsetDateTimeString format '{dateTimeString}'.");

            return parsedResult.GetValueOrThrow();
        }

        /// <summary>
        /// Converts the datetime to Nodatime Instant equivalent
        /// </summary>
        /// <param name="dateTime">DateTime to be converted</param>
        public static Instant ConvertDateTimeToInstant(DateTime dateTime)
        {
            var localDate = LocalDateTime.FromDateTime(dateTime);
            var zoned = localDate.InUtc();
            return zoned.ToInstant();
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
                throw new ArgumentException($"Invalid Localtime format '{timeString}'.");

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
            if (dayTo < dayFrom)
            {
                var holder = dayTo;
                dayTo = dayFrom;
                dayFrom = holder;
            }
            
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
            difference -= affectedHolidayCount;

            return difference;
        }

        /// <summary>
        /// Get the intersected business days count on the two date ranges
        /// </summary>
        /// <param name="sourceFrom">Source Date From</param>
        /// <param name="sourceTo">Source Date To</param>
        /// <param name="destinationFrom">Destination Date From</param>
        /// <param name="destinationTo">Destination Date To</param>
        public static decimal GetDateRangeDifference(Instant sourceFrom, Instant sourceTo, Instant destinationFrom, Instant destinationTo)
        {
            return destinationFrom <= sourceFrom ?
                GetBusinessDays(sourceFrom, destinationTo)
                : GetBusinessDays(destinationFrom, sourceTo);
        }

        /// <summary>
        /// Retrieves the minimum and maximum dates from the list of entities
        /// </summary>
        /// <param name="entities">List of Object</param>
        /// <param name="propertyFrom">Date from property name of the object</param>
        /// <param name="propertyTo">Date trom property name of the object</param>
        public static InstantRange GetMinMaxFromEntities<TEntity>(List<TEntity> entities, string propertyFrom, string propertyTo)
        {
            var dateFrom = typeof(TEntity).GetProperties()
                .FirstOrDefault(propertyInfo => propertyInfo.Name.Equals(propertyFrom, StringComparison.OrdinalIgnoreCase)
                    && propertyInfo.PropertyType.Name == typeof(Instant).Name);
            var dateTo = typeof(TEntity).GetProperties()
                .FirstOrDefault(propertyInfo => propertyInfo.Name.Equals(propertyTo, StringComparison.OrdinalIgnoreCase)
                    && propertyInfo.PropertyType.Name == typeof(Instant).Name);
            if (dateFrom == null || dateTo == null)
                throw new MissingFieldException("DateFrom/DateTo fields were not found.");

            var instants = new List<Instant>();
            instants.AddRange(entities.Select(obj => (Instant)obj.GetType().GetProperty(dateFrom.Name).GetValue(obj)));
            instants.AddRange(entities.Select(obj => (Instant)obj.GetType().GetProperty(dateTo.Name).GetValue(obj)));

            return GetMinMaxFromInstants(instants);
        }

        /// <summary>
        /// Retrieve the minimum and maximum dates from the list of instants
        /// </summary>
        /// <param name="instants">List of Instants</param>
        public static InstantRange GetMinMaxFromInstants(List<Instant> instants)
        {
            if (instants.Count == 0) return null;

            return new InstantRange()
            {
                StartDate = instants.Min(),
                EndDate = instants.Max()
            };
        }

        /// <summary>
        /// Retrieves the hours duration between two time
        /// </summary>
        /// <param name="timeIn">Time In</param>
        /// <param name="timeOut">Time Out</param>
        public static decimal GetHoursDuration(LocalTime? timeIn, LocalTime? timeOut)
        {
            if (timeIn == null || timeOut == null)
                return 0M;

            var timeDiff = timeOut.Value - timeIn.Value;
            var hours = Math.Abs((decimal)timeDiff.Hours);
            var minutes = Math.Abs((decimal)timeDiff.Minutes);
            var seconds = Math.Abs((decimal)timeDiff.Seconds);

            var duration = Math.Max((hours + (minutes / ApiConstants.MinutesPerHour) + (seconds / ApiConstants.SecondsPerHour)), 0);
            if (timeOut < timeIn)
                duration = ApiConstants.HoursPerDay - duration;

            return duration;
        }

        /// <summary>
        /// Returns the timestamp of the given instant
        /// </summary>
        /// <param name="instant">Instant where to extract the timestamp</param>
        public static string GetTimestamp(Instant instant)
        {
            return instant.ToDateTimeOffset().ToString("yyyyMMddHHmmssffff");
        }

        /// <summary>
        /// Returns the timestamp of the given instant
        /// </summary>
        public static string GetTimestamp()
        {
            return GetTimestamp(Instant.FromDateTimeOffset(DateTimeOffset.UtcNow));
        }

        /// <summary>
        /// Returns the timestamp of the current time
        /// </summary>
        /// <returns></returns>
        public static string GetTimestampNow()
        {
            return GetTimestamp(Instant.FromDateTimeOffset(DateTimeOffset.Now));
        }

        /// <summary>
        /// Get last week from latest date
        /// </summary>
        /// <returns></returns>
        public static Instant GetLastWeek()
        {
            var dateOffsetNow = new DateTimeOffset(
                DateTimeOffset.UtcNow.Year,
                DateTimeOffset.UtcNow.Month,
                DateTimeOffset.UtcNow.Day,
                0, 0, 0,
                new TimeSpan(0, 0, 0));

            return Instant.FromDateTimeOffset(dateOffsetNow)
                .Minus(Duration.FromDays(ApiConstants.DaysInWeek));
        }

        /// <summary>
        /// Converts Instant to string representation
        /// </summary>
        /// <param name="instant">Instant to convert</param>
        public static string ConvertToDateString(Instant instant)
        {
            return instant.ToString(ApiConstants.DefaultDateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converts Localtime to string representation
        /// </summary>
        /// <param name="localTime">Localtime to convert</param>
        public static string ConvertToLocatimeString(LocalTime localTime)
        {
            return localTime.ToString(ApiConstants.DefaultTimeFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Get Dates in between two dates
        /// </summary>
        /// <param name="dateFrom">Date From</param>
        /// <param name="dateTo">Date To</param>
        /// <param name="includeWeekends">Include Weekends in List</param>
        public static IEnumerable<Instant> GetDatesInBetween(
            Instant dateFrom,
            Instant dateTo,
            bool includeWeekends = true)
        {
            var duration = dateTo.Minus(dateFrom).Days;
            var weekends = new[] { IsoDayOfWeek.Saturday, IsoDayOfWeek.Sunday };
            var betweenDates = Enumerable.Range(0, duration + 1)
                .Select(offset => dateFrom.Plus(Duration.FromDays(offset)));

            betweenDates = includeWeekends ?
                betweenDates : betweenDates.Where(date => !weekends.Contains(date.InUtc().DayOfWeek));

            return betweenDates;
        }

        /// <summary>
        /// Retrieves week range of provided string date
        /// </summary>
        /// <param name="date">Date</param>
        public static InstantRange GetWeekRangeByDate(string date)
        {
            return GetWeekRangeByDate(ConvertStringToInstant(date));
        }

        /// <summary>
        /// Retrieves week range of provided date
        /// </summary>
        /// <param name="date">Date</param>
        public static InstantRange GetWeekRangeByDate(Instant date)
        {
            var weekRangesInMonth = GetWeeksInMonthByDate(date);
            var weekRange = weekRangesInMonth
                .FirstOrDefault(range => date >= range.StartDate.Value
                    && date <= range.EndDate.Value);

            return weekRange;
        }

        /// <summary>
        /// Retrieves the weeks in a month by specified date
        /// </summary>
        /// <param name="startDate">Start date</param>
        public static List<InstantRange> GetWeeksInMonthByDate(Instant startDate)
        {
            var monthStartDate = Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    startDate.InUtc().Year,
                    startDate.InUtc().Month,
                    1,
                    0, 0, 0, new TimeSpan(0, 0, 0)));

            // Adjust when date is past december.
            var yearOffset = startDate.InUtc().Year;
            var monthOffset = startDate.InUtc().Month + 1;
            if (monthOffset > 12)
            {
                var remainder = monthOffset % 12;
                monthOffset -= (12 * remainder);
                yearOffset += remainder;
            }

            var monthEndDate = Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    yearOffset,
                    monthOffset,
                    1,
                    0, 0, 0, new TimeSpan(0, 0, 0)))
                .Minus(Duration.FromDays(1));

            var utcDate = startDate.InUtc();
            var daysInMonth = utcDate.Calendar.GetDaysInMonth(utcDate.Year, utcDate.Month);
            var weekRanges = new List<InstantRange>();

            var weekRange = new InstantRange();
            var weekStartDate = monthStartDate;
            for (var dayIndex = 0; dayIndex < daysInMonth; ++dayIndex)
            {
                var date = weekStartDate.Plus(Duration.FromDays(dayIndex));
                if (date == monthEndDate || date.InUtc().DayOfWeek == IsoDayOfWeek.Sunday)
                {
                    weekRange.StartDate ??= date;
                    weekRange.EndDate = date;
                    weekRanges.Add(weekRange);
                    weekRange = new InstantRange();
                }
                else if (!weekRange.StartDate.HasValue)
                {
                    weekRange.StartDate = date;
                }
            }

            return ChangetartAndEndWeek(weekRanges);
        }

        /// <summary>
        /// Retrieves the weeks by a specified date range
        /// </summary>
        /// <param name="startDate">Start date</param>
        /// <param name="endDate">End date</param>
        public static List<InstantRange> GetWeeksByDateRange(Instant startDate, Instant endDate)
        {
            var endDateNoTime = endDate.GetDateNoTime();
            var days = Period.Between(startDate.InZone(DateTimeZone.Utc).LocalDateTime, endDate.InZone(DateTimeZone.Utc).LocalDateTime, PeriodUnits.Days);

            var monthlyWeekRange = new Dictionary<string, List<InstantRange>>();
            var weekRanges = new List<InstantRange>();
            var weekRange = new InstantRange();
            var dayIndex = 0;
            while(true)
            {
                var date = startDate.Plus(Duration.FromDays(dayIndex++));

                var utcDate = date.InUtc();
                var dateKey = $"{utcDate.Month}-{utcDate.Year}";
                var lastDayOfMonth = utcDate.Calendar.GetDaysInMonth(utcDate.Year, utcDate.Month);

                if (date.InUtc().Day == lastDayOfMonth)
                {
                    weekRange.StartDate ??= date;
                    weekRange.EndDate = date;
                    weekRanges.Add(weekRange);
                    weekRange = new InstantRange();
                    monthlyWeekRange.Add(dateKey, weekRanges);
                    weekRanges = new List<InstantRange>();

                    // End the week range
                    if (date >= endDateNoTime) { break; }
                }
                else if (date.InUtc().DayOfWeek == IsoDayOfWeek.Sunday)
                {
                    weekRange.StartDate ??= date;
                    weekRange.EndDate = date;
                    weekRanges.Add(weekRange);

                    // End the week range.
                    // Extend it if week is less than 3 days.
                    if (date >= endDateNoTime &&
                        weekRange.EndDate.Value.Minus(weekRange.StartDate.Value).Days > 3)
                    {
                        monthlyWeekRange.Add(dateKey, weekRanges);
                        break;
                    }

                    weekRange = new InstantRange();
                }
                else if (!weekRange.StartDate.HasValue)
                {
                    weekRange.StartDate = date;
                }
            }

            return monthlyWeekRange.Values.SelectMany(range => ChangetartAndEndWeek(range)).ToList();
        }

        /// <summary>
        /// Retrieves the months by a specified date range
        /// </summary>
        /// <param name="startDate">Start date</param>
        /// <param name="endDate">End date</param>
        public static List<string> GetMonthsByDateRange(Instant startDate, Instant endDate)
        {
            var monthsRange = new List<string>();
            var monthPeriods = Period.Between(startDate.InZone(DateTimeZone.Utc).LocalDateTime,
                endDate.InZone(DateTimeZone.Utc).LocalDateTime, PeriodUnits.YearMonthDay);

            for (int count = 0; count <= monthPeriods.Months; count++)
            {
                var date = (startDate.InZone(DateTimeZone.Utc).LocalDateTime + Period.FromMonths(count));
                monthsRange.Add(String.Format("{0:MMMM}", date) + " " + String.Format("{0:yyyy}", date));
            }

            return monthsRange;
        }

        /// <summary>
        /// Change the Start And End Week of a Month if less than 3 days
        /// </summary>
        /// <param name="weekRanges">Week Range of a Month</param>
        /// <returns></returns>
        private static List<InstantRange> ChangetartAndEndWeek(List<InstantRange> weekRanges)
        {
            var firstWeek = weekRanges.FirstOrDefault();
            if (firstWeek.EndDate.Value.Minus(firstWeek.StartDate.Value).Days < 3)
            {
                weekRanges = weekRanges
                    .Where(range => range != firstWeek)
                    .ToList();
                weekRanges.FirstOrDefault().StartDate = firstWeek.StartDate;
            }

            var lastWeek = weekRanges.LastOrDefault();
            if (lastWeek.EndDate.Value.Minus(lastWeek.StartDate.Value).Days < 3)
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
