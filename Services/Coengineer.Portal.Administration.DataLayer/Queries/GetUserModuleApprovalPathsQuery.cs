using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserModuleApprovalPathsQuery : DbQueryBase<UserModuleApprovalPath, UserModuleApprovalPathsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUserModuleApprovalPathsQuery(
            AdministrationDbContext context,
            DbRequest<UserModuleApprovalPathsCriteria> dbRequest = null)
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
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    userApprovalPath => userApprovalPath.UserId.Equals(Criteria.UserId))
                .ConditionalWhere(() => !Criteria.UserIds.IsNullOrEmpty(),
                    userApprovalPath => Criteria.UserIds.Contains(userApprovalPath.UserId))

                .ConditionalWhere(() => !Criteria.ApprovalPathIds.IsNullOrEmpty(),
                    userApprovalPath => Criteria.ApprovalPathIds.Contains(userApprovalPath.ApprovalPathId))

                .ConditionalInclude(() => Criteria.IncludeUser,
                    userApprovalPath => userApprovalPath.User)
                .ConditionalInclude(() => Criteria.IncludeModule,
                    userApprovalPath => userApprovalPath.Module)
                .ConditionalInclude(() => Criteria.IncludeApprovalPath && !Criteria.IncludeApprovalPathItems,
                    userApprovalPath => userApprovalPath.ApprovalPath)
                .ConditionalInclude(() => Criteria.IncludeApprovalPath && Criteria.IncludeApprovalPathItems,
                    userPath => userPath.ApprovalPath,
                    path => path.ApprovalPathItems,
                    item => item.Approver,
                    approver => approver.User);

            return await Task.Run(() => query);
        }
    }
}
