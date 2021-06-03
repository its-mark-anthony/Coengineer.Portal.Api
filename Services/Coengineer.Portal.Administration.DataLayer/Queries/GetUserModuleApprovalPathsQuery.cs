using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserModuleApprovalPathsQuery : DbQueryBase<UserModuleApprovalPath, UserModuleApprovalPathsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUserModuleApprovalPathsQuery(
            AdministrationDbContext context,
            Request<UserModuleApprovalPathsCriteria> dbRequest = null)
                : base(dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<UserModuleApprovalPath>> PerformQueryAsync()
        {
            var query = _context.UserModuleApprovalPaths
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    userApprovalPath => userApprovalPath.Id.Equals(Criteria.Id))

                .ConditionalWhere(() => Criteria.ModuleId.HasValue,
                    userApprovalPath => userApprovalPath.ModuleId.Equals(Criteria.ModuleId))
                .ConditionalWhere(() => Criteria.EntityType.HasValue,
                    userApprovalPath => userApprovalPath.Module.Code == Criteria.EntityType)

                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    userApprovalPath => userApprovalPath.UserId.Equals(Criteria.UserId))
                .ConditionalWhere(() => !Criteria.UserIds.IsNullOrEmpty(),
                    userApprovalPath => Criteria.UserIds.Contains(userApprovalPath.UserId))

                .ConditionalWhere(() => !Criteria.ApprovalPathIds.IsNullOrEmpty(),
                    userApprovalPath => Criteria.ApprovalPathIds.Contains(userApprovalPath.ApprovalPathId))

                .Include(entity => entity.User)
                .Include(entity => entity.Module)
                .Include(entity => entity.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                            .ThenInclude(approver => approver.User);
            return await Task.Run(() => query);
        }
    }
}
