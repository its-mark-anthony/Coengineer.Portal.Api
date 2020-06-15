using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserModuleApprovalPathsByApprovalPathIdsQuery : DbQueryCollectionBase<UserModuleApprovalPath>
    {
        private readonly IEnumerable<Guid> _approvalPathIds;
        private readonly AdministrationDbContext _context;

        public GetUserModuleApprovalPathsByApprovalPathIdsQuery(
            AdministrationDbContext context,
            IEnumerable<Guid> approvalPathIds)
        {
            _approvalPathIds = approvalPathIds;
            _context = context;
        }

        protected async override Task<IQueryable<UserModuleApprovalPath>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var query = _context.UserModuleApprovalPaths
                    .Where(userModuleApprovalPath => _approvalPathIds.Contains(userModuleApprovalPath.ApprovalPathId));

                TotalCount = query.Count();
                return query;
            });
        }
    }
}
