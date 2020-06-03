using System;
using Coengineer.Portal.Shared;
using NodaTime;
using NodaTime.Text;

namespace Coengineer.Portal.Core
{
    public class NodatimeUtility
    {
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
    }
}
