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
    public class GetOverdueTimesheetsQuery : DbQueryBase<Timesheet, TimesheetOverduesCriteria>
    {
        private readonly TimesheetDbContext _context;

        public GetOverdueTimesheetsQuery(
            TimesheetDbContext context,
            Request<TimesheetOverduesCriteria> request)
            : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var overdueOffset = DateTimeOffset.UtcNow.AddDays(Criteria.OverdueOffset * -1);
            var dateToday = Instant.FromDateTimeOffset(overdueOffset);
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
                        && Criteria.WeekStartEntry.Value <= timesheet.DateTo)

                .IncludeOrderByCollection(
                    new OrderByCollection<Timesheet>(
                        SortOrder.Descending,
                        entity => entity.DateTo));

            return await Task.Run(() => timesheets);
        }
    }
}
