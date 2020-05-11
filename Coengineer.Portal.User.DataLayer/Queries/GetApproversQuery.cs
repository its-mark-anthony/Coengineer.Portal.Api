using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetApproversQuery : DbQueryCollectionBase<Approver>
    {
        private readonly DbRequest _request;
        private readonly UsersDbContext _context;

        public GetApproversQuery(UsersDbContext context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.Approvers.AsQueryable()
                    .ApplyFiltering(_request.FilterQuery)
                    .ApplyPaging(_request.Paging)
                    .Include(approver => approver.User)
                    .Include(approver => approver.ApprovalPath)
                    .AsNoTracking()
            );
        }
    }
}
