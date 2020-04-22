using System;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public static class DateTimeExtension
    {
        public static LocalDateTime GetDateTime(this DateTime date)
        {
            return new LocalDateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, date.Millisecond);
        }
    }
}
