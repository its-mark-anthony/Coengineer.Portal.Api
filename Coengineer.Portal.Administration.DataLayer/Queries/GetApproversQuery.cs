using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApproversQuery : DbQueryCollectionBase<Approver>
    {
        private readonly DbRequest _request;
        private readonly AdministrationDbContext _context;

        public GetApproversQuery(AdministrationDbContext context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var query = _context.Approvers.AsQueryable()
                    .ApplyFiltering(_request.FilterQuery);

                TotalCount = query.Count();

                return query
                    .ApplyPaging(_request.Paging)
                    .Include(approver => approver.User)
                    .Include(approver => approver.ApprovalPath)
                    .AsNoTracking();
            });
        }
    }
}
