using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserApprovalPathByApprovalPathIdQuery : DbQueryCollectionBase<UserModuleApprovalPath>
    {
        private readonly Guid _approvalPathId;
        private readonly AdministrationDbContext _context;

        public GetUserApprovalPathByApprovalPathIdQuery(AdministrationDbContext context, Guid approvalPathId)
        {
            _approvalPathId = approvalPathId;
            _context = context;
        }

        protected async override Task<IQueryable<UserModuleApprovalPath>> PerformQueryAsync()
        {
            return await Task.Run(() => _context.UserModuleApprovalPaths
                .Where(userModuleApprovalPath => userModuleApprovalPath.ApprovalPathId == _approvalPathId));
        }
    }
}
