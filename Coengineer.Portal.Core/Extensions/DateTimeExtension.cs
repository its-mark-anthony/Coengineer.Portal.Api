using System;
using System.Globalization;
using Coengineer.Portal.Shared;
using NodaTime;
using NodaTime.Text;

namespace Coengineer.Portal.Core
{
    public static class DateTimeExtension
    {
        public static LocalDateTime ToLocalDateTime(this DateTime date)
        {
            return new LocalDateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, date.Millisecond);
        }

        public static LocalTime ToLocalTime(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return new LocalTime();

            var pattern = LocalTimePattern.CreateWithInvariantCulture("HH:mm:ss");
            var parseResult = pattern.Parse(input);
            var localTime = parseResult.GetValueOrThrow();

            return localTime;
        }

        public static string ToStringTime(this LocalTime input)
            =>  input.ToString("HH:mm:ss", CultureInfo.InvariantCulture.DateTimeFormat);

        public static LocalDateTime ToLocalDateTime(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) new LocalDateTime();

            var pattern = LocalDateTimePattern.CreateWithInvariantCulture(ApiConstants.DefaultMainDateFormat);
            var parseResult = pattern.Parse(input);
            if (parseResult.Success)
                return parseResult.GetValueOrThrow();

            pattern = LocalDateTimePattern.CreateWithInvariantCulture(ApiConstants.DefaultSubDateFormat);
            parseResult = pattern.Parse(input);
            if (parseResult.Success)
                return parseResult.GetValueOrThrow();

            pattern = LocalDateTimePattern.CreateWithInvariantCulture(ApiConstants.DefaultDateNoTimeFormat);
            parseResult = pattern.Parse(input);

            return parseResult.GetValueOrThrow();
        }

        public static decimal Difference(this LocalTime time1, LocalTime time2)
        {
            var lowerTime = time1;
            var higherTime = time2;

            if (time2 < time1)
            {
                lowerTime = time2;
                higherTime = time1;
            }

            var timeDiff = higherTime - lowerTime;
            var hours = (decimal)timeDiff.Hours;
            var minutes = (decimal)timeDiff.Minutes;
            var seconds = (decimal)timeDiff.Seconds;

            return (hours + (minutes / 60) + (seconds / 3600));
        }
    }
}
