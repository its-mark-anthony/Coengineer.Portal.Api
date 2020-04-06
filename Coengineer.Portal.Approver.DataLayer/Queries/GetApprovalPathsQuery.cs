using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class GetApprovalPathsQuery : DbQueryCollectionBase<ApprovalPath>
    {
        private readonly DbRequest _request;
        private readonly ApproversDbContext _context;

        public GetApprovalPathsQuery(DbRequest request, ApproversDbContext context)
        {
            _request = request;
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalPath>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.ApprovalPaths.AsQueryable()
                    .SelectPage(_request.Paging)
                    .AsNoTracking()
            );
        }
    }
}
