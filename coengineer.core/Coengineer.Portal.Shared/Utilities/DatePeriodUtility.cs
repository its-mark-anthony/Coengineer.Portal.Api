using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Shared
{
    public static class MonthlyTypeUtility
    {
        /// <summary>
        /// Returns true when the enumerable strings contains case insensitive value
        /// </summary>
        /// <param name="fieldValues">List of fields to be compared</param>
        /// <param name="containValue">The target value to be compared</param>
        public static bool IgnoreCaseContains(IEnumerable<string> fieldValues, string containValue)
        {
            return fieldValues.Select(item => item?.Trim().ToLowerInvariant()).Contains(containValue?.Trim().ToLowerInvariant());
        }

        public static List<DateOnlyRange> ConvertToDateOnlyRanges(IEnumerable<MonthlyType> monthlyTypes, int? year = null)
        {
            var currentYear = year ?? DateTime.Now.Year;

            var dateRanges = new List<DateOnlyRange>();
            foreach (var type in monthlyTypes)
            {
                var month = (int)type + 1;
                var startdate = new DateOnly(currentYear, month, 1);
                var endDate = startdate.AddMonths(1).AddDays(-1);

                dateRanges.Add(new DateOnlyRange
                {
                    StartDate = startdate,
                    EndDate = endDate,
                });
            }

            return dateRanges;
        }

        public static List<DateOnlyRange> GetYearDateRanges(int? year = null)
        {
            var targetYear = year ?? DateTime.Now.Year;

            var startDate = new DateOnly(targetYear, 1, 1);
            var endDate = new DateOnly(targetYear, 12, 31);

            var yearCount = endDate.Year - startDate.Year;

            var dateRanges = new List<DateOnlyRange>();
            var lastMonthCount = (yearCount * 12) + endDate.Month - startDate.Month;

            for (int count = 0; count <= lastMonthCount; count++)
            {
                dateRanges.Add(new DateOnlyRange
                {
                    StartDate = startDate.AddMonths(count),
                    EndDate = startDate.AddMonths(count+1).AddDays(-1),
                });
            }
            return dateRanges;
        }
    }
}
