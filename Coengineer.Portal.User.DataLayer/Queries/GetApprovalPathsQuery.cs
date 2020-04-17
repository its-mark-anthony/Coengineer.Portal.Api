using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetApprovalPathsQuery : DbQueryCollectionBase<ApprovalPath>
    {
        private readonly UsersDbContext _context;

        public GetApprovalPathsQuery(UsersDbContext context)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalPath>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.ApprovalPaths
                    .Where(approvalPath => !approvalPath.IsDeleted)
                    .AsNoTracking()
            );
        }
    }
}
