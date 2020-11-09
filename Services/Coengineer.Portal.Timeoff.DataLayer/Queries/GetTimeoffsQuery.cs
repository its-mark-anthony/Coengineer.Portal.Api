using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffsQuery : DbQueryCollectionBase<Timeoff>
    {
        private readonly DbRequest _request;
        private readonly TimeoffDbContext _context;

        public GetTimeoffsQuery(
            TimeoffDbContext context,
            DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var timeoffs = _context.Timeoffs
                    .AsNoTracking()
                    .ApplyFiltering(_request.FilterQuery);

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
