using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetEntityModuleApprovalPathsQuery : DbQueryBase<EntityModuleApprovalPath, EntityModuleApprovalPathsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetEntityModuleApprovalPathsQuery(
            AdministrationDbContext context,
            Request<EntityModuleApprovalPathsCriteria> dbRequest = null)
                : base(context.UserContext, dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<EntityModuleApprovalPath>> PerformQueryAsync()
        {
            var query = _context.EntityModuleApprovalPaths
                .ConditionalWhere(() => Criteria.Id.HasValue,
                   approvalPath => approvalPath.Id.Equals(Criteria.Id))

                .ConditionalWhere(() => Criteria.ModuleId.HasValue,
                    approvalPath => approvalPath.ModuleId.Equals(Criteria.ModuleId))

                .ConditionalWhere(() => Criteria.EntityType.HasValue,
                    approvalPath => approvalPath.EntityType == Criteria.EntityType)

                .ConditionalWhere(() => Criteria.ModuleType.HasValue,
                    approvalPath => approvalPath.Module.Code == Criteria.ModuleType)

                .ConditionalWhere(() => Criteria.EntityId.HasValue,
                    approvalPath => approvalPath.EntityId.Equals(Criteria.EntityId))

                .ConditionalWhere(() => !Criteria.ApprovalPathIds.IsNullOrEmpty(),
                    approvalPath => Criteria.ApprovalPathIds.Contains(approvalPath.ApprovalPathId))

                .Include(entity => entity.Module)
                .Include(entity => entity.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                            .ThenInclude(approver => approver.User);
            return await Task.Run(() => query);
        }
    }
}
