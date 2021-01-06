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

        public GetTimesheetsQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetsCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var timesheets = _context.Timesheets
                    .AsNoTracking()
                    .ApplyFiltering(_request.QueryCriteria)
                    .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                        timesheet => timesheet.Id == _request.Criteria.Id)
                    .ConditionalWhere(() => _request.Criteria.UserId.HasValue,
                        timesheet => timesheet.UserId == _request.Criteria.UserId)
                    .ConditionalInclude(() => !_request.Criteria.Statuses.IsNullOrEmpty(),
                        timesheet => _request.Criteria.Statuses.Contains(timesheet.Status))
                    .ConditionalInclude(() => !_request.Criteria.UserIds.IsNullOrEmpty(),
                        timesheet => _request.Criteria.UserIds.Contains(timesheet.UserId))
                    .ConditionalInclude(() => _request.Criteria.DateFrom.HasValue && _request.Criteria.DateTo.HasValue,
                        timesheet => ((timesheet.DateFrom >= _request.Criteria.DateFrom.Value
                            && timesheet.DateFrom <= _request.Criteria.DateTo.Value)
                                || (timesheet.DateTo >= _request.Criteria.DateFrom.Value
                                    && timesheet.DateTo <= _request.Criteria.DateTo.Value)));

                TotalCount = timesheets.Count();

                timesheets = timesheets
                    .Include(timesheet => timesheet.TimesheetApprovalHistories)
                    .Include(timesheet => timesheet.TimesheetDailies)
                        .ThenInclude(daily => daily.TimesheetEntries)
                    .OrderBy(timesheet => timesheet.DateFrom)
                    .ThenBy(timesheet => timesheet.CreatedOn)
                    .ApplyPaging(_request.Paging);

                timesheets = timesheets
                    .AsEnumerable()
                    .Select(timesheet => {
                        timesheet.TimesheetDailies = timesheet.TimesheetDailies
                            .AsQueryable()
                            .IncludeOrderByCollection(
                                new OrderByCollection<TimesheetDaily, TimesheetEntry>(
                                    SortOrder.Ascending,
                                    entity => entity.TimesheetEntries,
                                    property => property.TimeIn));
                        return timesheet;
                    })
                    .AsQueryable()
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timesheet, TimesheetDaily>(
                            SortOrder.Ascending,
                            entity => entity.TimesheetDailies,
                            entity => entity.DateEntry))
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timesheet, TimesheetApprovalHistory>(
                            SortOrder.Ascending,
                            entity => entity.TimesheetApprovalHistories,
                            property => property.ApprovedOn));

                // Post Filtering
                if (_request.Criteria.TaskIds != null && _request.Criteria.TaskIds.Count() > 0)
                {
                    timesheets = timesheets.Where(timesheet => timesheet.TimesheetDailies
                        .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                            .Any(timesheetEntry =>
                                _request.Criteria.TaskIds.Contains(timesheetEntry.TaskId)
                            )
                        ));
                }

                return timesheets;
            });
        }
    }
}
