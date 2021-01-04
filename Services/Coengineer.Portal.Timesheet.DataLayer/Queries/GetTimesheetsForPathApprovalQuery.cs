using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsForPathApprovalQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly ApprovalPathSummaryListDto _summaries;
        private readonly DbRequest<TimesheetsCriteria> _request;
        private readonly TimesheetDbContext _context;

        public GetTimesheetsForPathApprovalQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto summaries)
        {
            _context = context;
            _request = request;
            _summaries = summaries;
        }

        protected async override Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var userIds = _summaries.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);
                var timesheets = _context.Timesheets
                    .ApplyFiltering(_request.QueryCriteria)
                    .Where(timesheet => userIds.Contains(timesheet.UserId))
                    .ConditionalWhere(() => _summaries.Status.HasValue,
                        timesheet => timesheet.Status == _summaries.Status.Value)
                    .AsNoTracking();
                TotalCount = timesheets.Count();

                timesheets = timesheets
                    .Include(timesheet => timesheet.TimesheetApprovalHistories)
                    .Include(timesheet => timesheet.TimesheetDailies)
                        .ThenInclude(daily => daily.TimesheetEntries)
                    .OrderBy(timesheet => timesheet.DateFrom)
                    .ThenBy(timesheet => timesheet.CreatedOn)
                    .ApplyPaging(_request.Paging);

                timesheets = timesheets.AsEnumerable()
                    .Select(timesheet => {
                        timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories
                            .OrderBy(approvalHistory => approvalHistory.ApprovedOn);
                        timesheet.TimesheetDailies = timesheet.TimesheetDailies
                            .Select(daily =>
                            {
                                daily.TimesheetEntries = daily.TimesheetEntries
                                    .OrderBy(entry => entry.TimeIn);
                                return daily;
                            })
                            .OrderBy(daily => daily.DateEntry);
                        return timesheet;
                    })
                    .AsQueryable();

                return timesheets;
            });
        }
    }
}
