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

        public GetTimeoffApprovalHistoriesQuery(DbRequest request, TimeoffDbContext context)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<TimeoffApprovalHistory>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.TimeoffApprovalHistories
                    .ApplyFiltering(_request.FilterQuery)
                    .ApplyPaging(_request.Paging)
                    .AsNoTracking()
            );
        }
    }
}
