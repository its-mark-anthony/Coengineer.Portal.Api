using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffsQuery : DbQueryCollectionBase<Timeoff>
    {
        private readonly DbRequest _request;
        private readonly TimeoffDbContext _context;

        public GetTimeoffsQuery(DbRequest request, TimeoffDbContext context)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var query = _context.Timeoffs
                    .AsNoTracking()
                    .ApplyFiltering(_request.FilterQuery);

                TotalCount = query.Count();

                return query.ApplyPaging(_request.Paging)
                    .Include(timeoff => timeoff.TimeoffApprovalHistories);
            });
        }
    }
}
