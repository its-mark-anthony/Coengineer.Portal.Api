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
                    userApprovalPath => userApprovalPath.Id.Equals(Criteria.Id))

                .ConditionalWhere(() => Criteria.ModuleId.HasValue,
                    userApprovalPath => userApprovalPath.ModuleId.Equals(Criteria.ModuleId))
                .ConditionalWhere(() => Criteria.EntityType.HasValue,
                    userApprovalPath => userApprovalPath.Module.Code == Criteria.EntityType)

                .ConditionalWhere(() => !Criteria.ApprovalPathIds.IsNullOrEmpty(),
                    userApprovalPath => Criteria.ApprovalPathIds.Contains(userApprovalPath.ApprovalPathId))

                .Include(entity => entity.Module)
                .Include(entity => entity.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                            .ThenInclude(approver => approver.User);
            return await Task.Run(() => query);
        }
    }
}
