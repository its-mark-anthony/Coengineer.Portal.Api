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
        private readonly DbRequest _request;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetsForApprovalQuery(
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
                var query = _context.Timesheets.Where(timesheet => false).AsNoTracking();
                foreach (var summary in _summaries.ApprovalPathSummaries)
                {
                    var subQuery = _context.Timesheets
                        .Where(timesheet => timesheet.Status == (int)ApprovalStatus.WaitingForApproval
                            && timesheet.ApprovalSequenceNumber == summary.ApprovalOrderNumber
                            && summary.UserIds.Contains(timesheet.UserId))
                        .AsNoTracking();

                    query = query.Union(subQuery);
                }
                TotalCount = query.Count();

                query = query
                    .ApplyPaging(_request.Paging)
                    .Include(timesheet => timesheet.TimesheetApprovalHistories)
                    .Include(timesheet => timesheet.TimesheetDailies)
                        .ThenInclude(daily => daily.TimesheetEntries);

                return query;
            });
        }
    }
}
