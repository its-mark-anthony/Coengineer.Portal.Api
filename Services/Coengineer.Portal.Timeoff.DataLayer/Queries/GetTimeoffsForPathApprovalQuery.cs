using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffsForPathApprovalQuery : DbQueryCollectionBase<Timeoff>
    {
        private readonly ApprovalPathSummaryListDto _summaryList;
        private readonly DbRequest<TimeoffsCriteria> _request;
        private readonly TimeoffDbContext _context;

        public GetTimeoffsForPathApprovalQuery(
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
                var userIds = _summaryList.ApprovalPathSummaries.SelectMany(summary => summary.UserIds);
                var timeoffs = _context.Timeoffs
                    .ApplyFiltering(_request.QueryCriteria)
                    .Where(timeoff => userIds.Contains(timeoff.UserId))
                    .ConditionalWhere(() => _summaryList.Status.HasValue,
                        timeoff => timeoff.Status == _summaryList.Status.Value)
                    .AsNoTracking();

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
