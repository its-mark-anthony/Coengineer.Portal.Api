using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsQuery : DbQueryBase<Timesheet, TimesheetsCriteria>
    {
        private readonly TimesheetDbContext _context;

        public GetTimesheetsQuery(
            TimesheetDbContext context,
            Request<TimesheetsCriteria> request)
            : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var timesheets = _context.Timesheets

                .Include(timesheet => timesheet.TimesheetDailies)
                .ThenInclude(daily => daily.TimesheetEntries)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    timesheet => timesheet.Id == Criteria.Id)
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    timesheet => Criteria.Ids.Contains(timesheet.Id))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == Criteria.UserId)
                .ConditionalWhere(() => !Criteria.UserIds.IsNullOrEmpty(),
                    timesheet => Criteria.UserIds.Contains(timesheet.UserId))
                .ConditionalWhere(() => Criteria.WeekStartEntry.HasValue,
                    timesheet => Criteria.WeekStartEntry.Value >= timesheet.DateFrom
                        && Criteria.WeekStartEntry.Value <= timesheet.DateTo)
                .ConditionalWhere(() => Criteria.DateFrom.HasValue && Criteria.DateTo.HasValue,
                    timesheet => timesheet.TimesheetDailies
                        .Any(daily => daily.DateEntry >= Criteria.DateFrom.Value
                            && daily.DateEntry <= Criteria.DateTo.Value))
                .ConditionalWhere(() => !Criteria.TaskIds.IsNullOrEmpty(),
                    timesheet => timesheet.TimesheetDailies
                    .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                        .Any(timesheetEntry =>
                            Criteria.TaskIds.Contains(timesheetEntry.TaskId)
                        )
                    ))
                .IncludeOrderByCollection(
                    new OrderByCollection<Timesheet>(
                        SortOrder.Descending,
                        entity => entity.DateTo));

            if (Criteria.SortEntries)
            {
                timesheets = timesheets
                    .IncludeOrderByCollection(
                    new OrderByCollection<Timesheet, TimesheetDaily>(
                        SortOrder.Descending,
                        entity => entity.TimesheetDailies,
                        property => property.DateEntry))
                    .IncludeOrderByCollection(
                    new OrderByCollection<Timesheet, TimesheetDaily, TimesheetEntry>(
                        SortOrder.Ascending,
                        entity => entity.TimesheetDailies,
                        columnGroup => columnGroup.TimesheetEntries,
                        property => property.TimeIn));
            }

            return await Task.Run(() => timesheets);
        }
    }
}
