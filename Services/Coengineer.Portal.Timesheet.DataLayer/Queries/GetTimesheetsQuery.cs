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
        private readonly ApprovalPathSummaryListDto _approvalSummaries;

        public GetTimesheetsQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto approvalSummaries = null)
        {
            _context = context;
            _request = request;
            _approvalSummaries = approvalSummaries;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var timesheets = _context.Timesheets
                .AsNoTracking()

                .ConditionalInclude(() => _request.Criteria.IncludeHistory,
                    timesheet => timesheet.TimesheetApprovalHistories)
                .ConditionalInclude(() => _request.Criteria.IncludeDaily,
                    timesheet => timesheet.TimesheetDailies)
                .ConditionalInclude(() => _request.Criteria.IncludeEntry,
                    timesheet => timesheet.TimesheetDailies,
                    daily => daily.TimesheetEntries)

                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    timesheet => timesheet.Id == _request.Criteria.Id)
                .ConditionalWhere(() => _request.Criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == _request.Criteria.UserId)
                .ConditionalWhere(() => !_request.Criteria.Statuses.IsNullOrEmpty(),
                    timesheet => _request.Criteria.Statuses.Contains(timesheet.Status))
                .ConditionalWhere(() => !_request.Criteria.UserIds.IsNullOrEmpty(),
                    timesheet => _request.Criteria.UserIds.Contains(timesheet.UserId))
                .ConditionalWhere(() => _request.Criteria.DateEntry.HasValue,
                    timesheet => _request.Criteria.DateEntry.Value >= timesheet.DateFrom
                        && _request.Criteria.DateEntry.Value <= timesheet.DateTo)
                .ConditionalWhere(() => _request.Criteria.DateFrom.HasValue && _request.Criteria.DateTo.HasValue,
                    timesheet => ((timesheet.DateFrom >= _request.Criteria.DateFrom.Value
                        && timesheet.DateFrom <= _request.Criteria.DateTo.Value)
                            || (timesheet.DateTo >= _request.Criteria.DateFrom.Value
                                && timesheet.DateTo <= _request.Criteria.DateTo.Value)))
                .ConditionalWhere(() => !_request.Criteria.TaskIds.IsNullOrEmpty(),
                    timesheet => timesheet.TimesheetDailies
                    .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                        .Any(timesheetEntry =>
                            _request.Criteria.TaskIds.Contains(timesheetEntry.TaskId)
                        )
                    ))
                .ConditionalWhere(() => _request.Criteria.ApproverId.HasValue && _request.Criteria.IncludeHistory,
                    timesheets => timesheets.TimesheetApprovalHistories
                        .Any(history => history.ApproverId.Equals(_request.Criteria.ApproverId.Value)));

            if (_request.Criteria.SortHistory)
            {
                timesheets = timesheets.IncludeOrderByCollection(
                    new OrderByCollection<Timesheet, TimesheetApprovalHistory>(
                        SortOrder.Ascending,
                        entity => entity.TimesheetApprovalHistories,
                        property => property.ApprovedOn));
            }

            if (_request.Criteria.SortDaily)
            {
                timesheets = timesheets.IncludeOrderByCollection(
                    new OrderByCollection<Timesheet, TimesheetDaily>(
                        SortOrder.Ascending,
                        entity => entity.TimesheetDailies,
                        entity => entity.DateEntry));
            }

            if (_request.Criteria.SortEntry)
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
                        .Where(timesheet => timesheet.Status == ApprovalStatus.WaitingForApproval
                            && timesheet.ApprovalSequenceNumber == summary.ApprovalOrderNumber
                            && summary.UserIds.Contains(timesheet.UserId))
                        .AsNoTracking();

                    summaryTimesheet = summaryTimesheet.Union(subQuery);
                }
                timesheets = summaryTimesheet;
            }

            return await FilterEntitiesAsync(timesheets, _request);
        }
    }
}
