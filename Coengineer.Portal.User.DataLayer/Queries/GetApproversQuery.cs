using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetApproversQuery : DbQueryCollectionBase<Approver>
    {
        private readonly UsersDbContext _context;

        public GetApproversQuery(UsersDbContext context)
        {
            _context = context;
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.Approvers
                    .Include(approver => approver.User)
                    .Include(approver => approver.ApprovalPath)
                    .AsNoTracking()
            );
        }
    }
}
