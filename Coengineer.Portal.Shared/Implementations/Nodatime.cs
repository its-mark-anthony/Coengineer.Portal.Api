using System;
using System.Collections.Generic;
using System.Text;
using NodaTime;

namespace Coengineer.Portal.Shared.Implementations
{
    public static class Nodatime
    {
        public static LocalDateTime GetDateTime(this DateTime date)
        {
            return new LocalDateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, date.Millisecond);
        }
    }
}
