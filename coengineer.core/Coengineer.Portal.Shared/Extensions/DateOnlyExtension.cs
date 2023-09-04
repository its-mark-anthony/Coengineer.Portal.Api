using System;

namespace Coengineer.Portal.Shared
{
    public static class DateOnlyExtension
    {
        /// <summary>
        /// Returns the Month-Year of the Date
        /// </summary>s
        /// <param name="date">Target Date Month</param>
        public static string GetMonthYearFormat(this DateOnly date)
        {
            return String.Format("{0:MMM-yy}", date);
        }

        /// <summary>
        /// Returns the formatted the Date
        /// </summary>s
        /// <param name="date">Target formatted Date</param>
        public static string GetDateStringByFormat(this DateOnly date, string dateFormat)
        {
            return String.Format(dateFormat, date);
        }
    }
}
