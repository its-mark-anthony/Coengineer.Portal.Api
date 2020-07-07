using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffApprovalHistoriesQuery : DbQueryCollectionBase<TimeoffApprovalHistory>
    {
        private readonly DbRequest _request;
        private readonly TimeoffDbContext _context;

        public GetTimeoffApprovalHistoriesQuery(
            TimeoffDbContext context,
            DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<TimeoffApprovalHistory>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var query = _context.TimeoffApprovalHistories
                    .ApplyFiltering(_request.FilterQuery);
                TotalCount = query.Count();

                return query
                    .ApplyPaging(_request.Paging)
                    .AsNoTracking();
            });
        }
    }
}
