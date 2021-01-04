using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffsForApprovalQuery : DbQueryCollectionBase<Timeoff>
    {
        private readonly ApprovalPathSummaryListDto _summaryList;
        private readonly DbRequest<TimeoffsCriteria> _request;
        private readonly TimeoffDbContext _context;

        public GetTimeoffsForApprovalQuery(
            TimeoffDbContext context,
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto summaryList)
        {
            _context = context;
            _request = request;
            _summaryList = summaryList;
        }

        protected async override Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var timeoffs = _context.Timeoffs.Where(timeoff => false).AsNoTracking();

                foreach (var summary in _summaryList.ApprovalPathSummaries)
                {
                    var subQuery = _context.Timeoffs
                        .Where(timeoff => timeoff.Status == ApprovalStatus.WaitingForApproval
                            && timeoff.ApprovalSequenceNumber == summary.ApprovalOrderNumber
                            && summary.UserIds.Contains(timeoff.UserId));
                    timeoffs = timeoffs.Union(subQuery);
                }

                TotalCount = timeoffs.Count();

                timeoffs = timeoffs
                    .Include(timeoff => timeoff.TimeoffApprovalHistories)
                    .OrderBy(timeoff => timeoff.DateFrom)
                    .ApplyPaging(_request.Paging);

                timeoffs = timeoffs.AsEnumerable()
                    .Select(timeoff => {
                        timeoff.TimeoffApprovalHistories = timeoff.TimeoffApprovalHistories
                            .AsQueryable()
                            .ToOrderedHashset(history => history.ApprovedOn);
                        return timeoff;
                    })
                .AsQueryable();

                return timeoffs;
            });
        }
    }
}
