using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetOverdueTimesheetsQuery : DbQueryBase<Timesheet, TimesheetsCriteria>
    {
        private readonly TimesheetDbContext _context;

        public GetOverdueTimesheetsQuery(
            TimesheetDbContext context,
            Request<TimesheetsCriteria> request)
            : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var dateToday = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
            var timesheets = _context.Timesheets
                .AsNoTracking()

                .Where(timesheet => timesheet.DateTo < dateToday)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    timesheet => timesheet.Id == Criteria.Id)
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    timesheet => Criteria.Ids.Contains(timesheet.Id))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == Criteria.UserId)
                .ConditionalWhere(() => !Criteria.UserIds.IsNullOrEmpty(),
                    timesheet => Criteria.UserIds.Contains(timesheet.UserId))
                .ConditionalWhere(() => Criteria.DateFrom.HasValue && Criteria.DateTo.HasValue,
                    timesheet => timesheet.TimesheetDailies
                        .Any(daily => daily.DateEntry >= Criteria.DateFrom.Value
                            && daily.DateEntry <= Criteria.DateTo.Value))
                .ConditionalWhere(() => Criteria.WeekStartEntry.HasValue,
                    timesheet => Criteria.WeekStartEntry.Value >= timesheet.DateFrom
                        && Criteria.WeekStartEntry.Value <= timesheet.DateTo);

            if (Criteria.SortTimesheet)
            {
                timesheets = timesheets
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timesheet>(
                            SortOrder.Descending,
                            entity => entity.DateTo));
            }

            return await Task.Run(() => timesheets);
        }
    }
}
