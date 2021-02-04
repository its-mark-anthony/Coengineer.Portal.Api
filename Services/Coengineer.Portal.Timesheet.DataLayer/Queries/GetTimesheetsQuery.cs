using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly TimesheetDbContext _context;
        private readonly DbRequest<TimesheetsCriteria> _request;
        private readonly TimesheetsCriteria _criteria;
        private readonly ApprovalPathSummaryListDto _approvalSummaries;

        public GetTimesheetsQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto approvalSummaries = null)
        {
            _context = context;
            _request = request ?? new DbRequest<TimesheetsCriteria>();
            _criteria = _request.Criteria;
            _approvalSummaries = approvalSummaries;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var timesheets = _context.Timesheets
                .AsNoTracking()

                .ConditionalInclude(() => _criteria.IncludeHistory,
                    timesheet => timesheet.TimesheetApprovalHistories)
                .ConditionalInclude(() => _criteria.IncludeDaily,
                    timesheet => timesheet.TimesheetDailies)
                .ConditionalInclude(() => _criteria.IncludeEntry,
                    timesheet => timesheet.TimesheetDailies,
                    daily => daily.TimesheetEntries)

                .ConditionalWhere(() => _criteria.Id.HasValue,
                    timesheet => timesheet.Id == _criteria.Id)
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == _criteria.UserId)
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    timesheet => _criteria.Statuses.Contains(timesheet.Status))
                .ConditionalWhere(() => !_criteria.UserIds.IsNullOrEmpty(),
                    timesheet => _criteria.UserIds.Contains(timesheet.UserId))
                .ConditionalWhere(() => _criteria.DateFrom.HasValue,
                    timesheet => timesheet.DateFrom >= _criteria.DateFrom)
                .ConditionalWhere(() => _criteria.DateTo.HasValue,
                    timesheet => timesheet.DateTo <= _criteria.DateTo)
                .ConditionalWhere(() => _criteria.WeekStartEntry.HasValue,
                    timesheet => _criteria.WeekStartEntry.Value >= timesheet.DateFrom
                        && _criteria.WeekStartEntry.Value <= timesheet.DateTo)
                .ConditionalWhere(() => !_criteria.TaskIds.IsNullOrEmpty(),
                    timesheet => timesheet.TimesheetDailies
                    .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                        .Any(timesheetEntry =>
                            _criteria.TaskIds.Contains(timesheetEntry.TaskId)
                        )
                    ))
                .ConditionalWhere(() => _criteria.ApproverId.HasValue && _criteria.IncludeHistory,
                    timesheets => timesheets.TimesheetApprovalHistories
                        .Any(history => history.ApproverId.Equals(_criteria.ApproverId.Value)));

            if (_criteria.IncludeDaily)
            {
                timesheets = timesheets
                    .AsEnumerable()
                    .Select(timesheet =>
                    {
                        timesheet.TimesheetDailies = timesheet.TimesheetDailies
                            .AsQueryable()
                            .ConditionalWhere(() => _criteria.DateEntry.HasValue,
                                daily => daily.DateEntry == _criteria.DateEntry.Value)
                            .ConditionalWhere(() => _criteria.DateFrom.HasValue,
                                daily => daily.DateEntry >= _criteria.DateFrom)
                            .ConditionalWhere(() => _criteria.DateTo.HasValue,
                                daily => daily.DateEntry <= _criteria.DateTo)
                            .ToHashSet();
                        if (_criteria.IncludeEntry)
                        {
                            timesheet.TimesheetDailies = timesheet.TimesheetDailies
                                .Select(daily =>
                                {
                                    daily.TimesheetEntries = daily.TimesheetEntries
                                        .AsQueryable()
                                        .ConditionalWhere(() => !_criteria.TaskIds.IsNullOrEmpty(),
                                            entry => _criteria.TaskIds.Contains(entry.TaskId))
                                        .ToHashSet();

                                    return daily;
                                })
                                .ToHashSet();
                        }

                        return timesheet;
                    })
                    .AsQueryable();
            }

            if (_criteria.SortHistory)
            {
                timesheets = timesheets.IncludeOrderByCollection(
                    new OrderByCollection<Timesheet, TimesheetApprovalHistory>(
                        SortOrder.Ascending,
                        entity => entity.TimesheetApprovalHistories,
                        property => property.ApprovedOn));
            }

            if (_criteria.SortTimesheet)
            {
                timesheets = timesheets
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timesheet>(
                            SortOrder.Descending,
                            entity => entity.DateTo));
            }

            if (_criteria.SortDaily)
            {
                timesheets = timesheets.IncludeOrderByCollection(
                    new OrderByCollection<Timesheet, TimesheetDaily>(
                        SortOrder.Ascending,
                        entity => entity.TimesheetDailies,
                        entity => entity.DateEntry));
            }

            if (_criteria.SortEntry)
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
                var summaryTimesheet = _context.Timesheets.Where(timesheet => false).AsNoTracking();
                foreach (var summary in _approvalSummaries.ApprovalPathSummaries)
                {
                    var subQuery = timesheets
                        .ConditionalWhere(() => _criteria.Statuses.IsNullOrEmpty(),
                            timesheet => timesheet.Status == ApprovalStatus.WaitingForApproval
                                && timesheet.ApprovalSequenceNumber == summary.ApprovalOrderNumber)
                        .ConditionalWhere(() => !summary.UserIds.IsNullOrEmpty(),
                            timesheet =>  summary.UserIds.Contains(timesheet.UserId))
                        .AsNoTracking();

                    summaryTimesheet = summaryTimesheet.Union(subQuery);
                }
                timesheets = summaryTimesheet;
            }

            return await FilterEntitiesAsync(timesheets, _request);
        }
    }
}
