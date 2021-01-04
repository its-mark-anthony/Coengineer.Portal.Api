using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsForApprovalQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly ApprovalPathSummaryListDto _summaries;
        private readonly DbRequest<TimesheetsCriteria> _request;
        private readonly TimesheetDbContext _context;

        public GetTimesheetsForApprovalQuery(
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
                var timesheets = _context.Timesheets.Where(timesheet => false).AsNoTracking();
                foreach (var summary in _summaries.ApprovalPathSummaries)
                {
                    var subQuery = _context.Timesheets
                        .Where(timesheet => timesheet.Status == ApprovalStatus.WaitingForApproval
                            && timesheet.ApprovalSequenceNumber == summary.ApprovalOrderNumber
                            && summary.UserIds.Contains(timesheet.UserId))
                        .AsNoTracking();

                    timesheets = timesheets.Union(subQuery);
                }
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
