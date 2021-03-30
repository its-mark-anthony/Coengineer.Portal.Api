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
    public class GetTimesheetsQuery : DbQueryBase<Timesheet, TimesheetsCriteria>
    {
        private readonly TimesheetDbContext _context;

        public GetTimesheetsQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetsCriteria> request)
            : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var dateToday = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
            var nonApprovedStatuses = CommonUtility.GetUnsubmittedStatuses();
            var timesheets = _context.Timesheets
                .AsNoTracking()

                .ConditionalInclude(() => Criteria.IncludeDaily,
                    timesheet => timesheet.TimesheetDailies)
                .ConditionalInclude(() => Criteria.IncludeEntry,
                    timesheet => timesheet.TimesheetDailies,
                    daily => daily.TimesheetEntries)

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    timesheet => timesheet.Id == Criteria.Id)
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == Criteria.UserId)
                .ConditionalWhere(() => !Criteria.Statuses.IsNullOrEmpty(),
                    timesheet => Criteria.Statuses.Contains(timesheet.Status))
                .ConditionalWhere(() => !Criteria.UserIds.IsNullOrEmpty(),
                    timesheet => Criteria.UserIds.Contains(timesheet.UserId))
                .ConditionalWhere(() => Criteria.DateFrom.HasValue && Criteria.DateTo.HasValue,
                    timesheet => timesheet.TimesheetDailies
                        .Any(daily => daily.DateEntry >= Criteria.DateFrom.Value
                            && daily.DateEntry <= Criteria.DateTo.Value))
                .ConditionalWhere(() => Criteria.WeekStartEntry.HasValue,
                    timesheet => Criteria.WeekStartEntry.Value >= timesheet.DateFrom
                        && Criteria.WeekStartEntry.Value <= timesheet.DateTo)
                .ConditionalWhere(() => Criteria.IsOverdue,
                    timesheet => timesheet.DateTo < dateToday
                        && nonApprovedStatuses.Contains(timesheet.Status))
                .ConditionalWhere(() => !Criteria.TaskIds.IsNullOrEmpty(),
                    timesheet => timesheet.TimesheetDailies
                    .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                        .Any(timesheetEntry =>
                            Criteria.TaskIds.Contains(timesheetEntry.TaskId)
                        )
                    ));

            if (Criteria.SortTimesheet)
            {
                timesheets = timesheets
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timesheet>(
                            SortOrder.Descending,
                            entity => entity.DateTo));
            }

            if (Criteria.SortDaily)
            {
                timesheets = timesheets.IncludeOrderByCollection(
                    new OrderByCollection<Timesheet, TimesheetDaily>(
                        SortOrder.Ascending,
                        entity => entity.TimesheetDailies,
                        entity => entity.DateEntry));
            }

            if (Criteria.SortEntry)
            {
                timesheets = timesheets
                    .AsEnumerable()
                    .Select(timesheet =>
                    {
                        timesheet.TimesheetDailies = timesheet.TimesheetDailies
                            .AsQueryable()
                            .IncludeOrderByCollection(
                                new OrderByCollection<TimesheetDaily, TimesheetEntry>(
                                    SortOrder.Ascending,
                                    entity => entity.TimesheetEntries,
                                    entity => entity.TimeIn));
                        return timesheet;
                    })
                    .AsQueryable();
            }

            return await Task.Run(() => timesheets);
        }
    }
}
