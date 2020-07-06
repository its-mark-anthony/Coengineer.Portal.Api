using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    [BypassSecurityChain]
    public class GetTimesheetsForPathApprovalQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly ApprovalPathSummaryListDto _summaries;
        private readonly DbRequest _request;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetsForPathApprovalQuery(
            TimesheetsDbContext context,
            DbRequest request,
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
                    .ApplyFiltering(_request.FilterQuery)
                    .Where(timesheet => timesheet.Status == ApprovalStatus.WaitingForApproval
                        && userIds.Contains(timesheet.UserId))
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
                            .AsQueryable()
                            .ToOrderedHashset(approvalHistory => approvalHistory.ApprovedOn);
                        timesheet.TimesheetDailies = timesheet.TimesheetDailies
                            .Select(daily =>
                            {
                                daily.TimesheetEntries = daily.TimesheetEntries
                                    .AsQueryable()
                                    .ToOrderedHashset(entry => entry.TimeIn);
                                return daily;
                            })
                            .AsQueryable()
                            .ToOrderedHashset(daily => daily.DateEntry);
                        return timesheet;
                    })
                    .AsQueryable();

                return timesheets;
            });
        }
    }
}
