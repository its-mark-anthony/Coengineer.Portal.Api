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
                var query = _context.Timesheets
                    .ApplyFiltering(_request.FilterQuery)
                    .Where(timesheet => timesheet.Status == (int)ApprovalStatus.WaitingForApproval
                        && userIds.Contains(timesheet.UserId))
                    .AsNoTracking();

                TotalCount = query.Count();
                query = query.ApplyPaging(_request.Paging)
                    .Include(timesheet => timesheet.TimesheetApprovalHistories)
                    .Include(timesheet => timesheet.TimesheetDailies)
                        .ThenInclude(daily => daily.TimesheetEntries);

                return query;
            });
        }
    }
}
