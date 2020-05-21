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
            if (!parseResult.Success)
            {
                pattern = LocalDateTimePattern.CreateWithInvariantCulture(ApiConstants.DefaultSubDateFormat);
                parseResult = pattern.Parse(input);
            }
            var localDateTime = parseResult.GetValueOrThrow();

            return localDateTime;
        }
    }
}
