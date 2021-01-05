using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffsQuery : DbQueryCollectionBase<Timeoff>
    {
        private readonly DbRequest<TimeoffsCriteria> _request;
        private readonly TimeoffDbContext _context;

        public GetTimeoffsQuery(
            TimeoffDbContext context,
            DbRequest<TimeoffsCriteria> request)
        {
            _context = context;
            _request = request ?? new DbRequest<TimeoffsCriteria>();
        }

        protected override async Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var timeoffs = _context.Timeoffs
                    .AsNoTracking()
                    .ApplyFiltering(_request.QueryCriteria);

                TotalCount = timeoffs.Count();

                timeoffs = timeoffs
                    .ConditionalInclude(() => _request.Criteria.IncludeHistory,
                        timeoff => timeoff.TimeoffApprovalHistories)
                    .OrderBy(timeoff => timeoff.DateFrom)
                    .ApplyPaging(_request.Paging);

                if (_request.Criteria.IncludeHistory)
                {
                    timeoffs = timeoffs
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timeoff, TimeoffApprovalHistory>(
                            SortOrder.Ascending,
                            entity => entity.TimeoffApprovalHistories,
                            property => property.ApprovedOn));
                }

                return timeoffs;
            });
        }
    }
}
