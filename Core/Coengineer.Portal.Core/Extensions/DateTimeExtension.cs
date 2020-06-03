using System;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public static class DateTimeExtension
    {
        public static Instant ToInstant(this DateTime date)
        {
            return Instant.FromDateTimeUtc(date);
        }

        //public static decimal Difference(this LocalTime time1, LocalTime time2)
        //{
        //    var lowerTime = time1;
        //    var higherTime = time2;

        //    if (time2 < time1)
        //    {
        //        lowerTime = time2;
        //        higherTime = time1;
        //    }

        //    var timeDiff = higherTime - lowerTime;
        //    var hours = (decimal)timeDiff.Hours;
        //    var minutes = (decimal)timeDiff.Minutes;
        //    var seconds = (decimal)timeDiff.Seconds;

        //    return (hours + (minutes / 60) + (seconds / 3600));
        //}
    }
}
