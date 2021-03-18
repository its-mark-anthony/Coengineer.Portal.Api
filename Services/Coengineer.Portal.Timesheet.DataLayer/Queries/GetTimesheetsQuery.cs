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
        private readonly ApprovalPathSummaryListDto _approvalSummaries;

        public GetTimesheetsQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto approvalSummaries = null)
            : base(request)
        {
            _context = context;
            _approvalSummaries = approvalSummaries;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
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
                    timesheet => timesheet.DateFrom <= NodatimeUtility.GetLastWeek()
                        && nonApprovedStatuses.Contains(timesheet.Status))
                .ConditionalWhere(() => !Criteria.TaskIds.IsNullOrEmpty(),
                    timesheet => timesheet.TimesheetDailies
                    .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                        .Any(timesheetEntry =>
                            Criteria.TaskIds.Contains(timesheetEntry.TaskId)
                        )
                    ));

            if (Criteria.IncludeDaily)
            {
                timesheets = timesheets
                    .AsEnumerable()
                    .Select(timesheet =>
                    {
                        timesheet.TimesheetDailies = timesheet.TimesheetDailies
                            .AsQueryable()
                            .ConditionalWhere(() => Criteria.DateEntry.HasValue,
                                daily => daily.DateEntry == Criteria.DateEntry.Value)
                            .ConditionalWhere(() => Criteria.DateFrom.HasValue,
                                daily => daily.DateEntry >= Criteria.DateFrom)
                            .ConditionalWhere(() => Criteria.DateTo.HasValue,
                                daily => daily.DateEntry <= Criteria.DateTo)
                            .ToHashSet();
                        if (Criteria.IncludeEntry)
                        {
                            timesheet.TimesheetDailies = timesheet.TimesheetDailies
                                .Select(daily =>
                                {
                                    daily.TimesheetEntries = daily.TimesheetEntries
                                        .AsQueryable()
                                        .ConditionalWhere(() => !Criteria.TaskIds.IsNullOrEmpty(),
                                            entry => Criteria.TaskIds.Contains(entry.TaskId))
                                        .ToHashSet();

                                    return daily;
                                })
                                .ToHashSet();
                        }

                        return timesheet;
                    })
                    .AsQueryable();
            }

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

            if (_approvalSummaries != null)
            {
                var summaryTimesheet = timesheets
                    .Where(timesheet => false).AsNoTracking();

                foreach (var summary in _approvalSummaries.ApprovalPathSummaries)
                {
                    var subQuery = timesheets
                        .ConditionalWhere(() => Criteria.Statuses.IsNullOrEmpty(),
                            timesheet => timesheet.Status == ApprovalStatus.WaitingForApproval
                                && timesheet.ApprovalSequenceNumber == summary.ApprovalOrderNumber)
                        .ConditionalWhere(() => !summary.UserIds.IsNullOrEmpty(),
                            timesheet =>  summary.UserIds.Contains(timesheet.UserId))
                        .AsNoTracking();

                    summaryTimesheet = summaryTimesheet.Union(subQuery);
                }
                timesheets = summaryTimesheet;
            }

            return await Task.Run(() => timesheets);
        }
    }
}
