using System;
using NodaTime;

namespace Coengineer.Portal.Shared.Extentions
{
    public static class DateTimeExtention
    {
        public static LocalDateTime GetDateTime(this DateTime date)
        {
            return new LocalDateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, date.Millisecond);
        }
    }
}
