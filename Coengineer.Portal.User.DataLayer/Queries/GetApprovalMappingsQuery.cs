using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetApprovalMappingsQuery : DbQueryCollectionBase<ApprovalMapping>
    {
        private readonly UsersDbContext _context;

        public GetApprovalMappingsQuery(UsersDbContext context)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalMapping>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.ApprovalMappings
                    .Where(approvalMapping => !approvalMapping.IsDeleted)
                    .AsNoTracking()
            );
        }
    }
}
