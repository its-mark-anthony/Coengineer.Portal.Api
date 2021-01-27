using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserModuleApprovalPathsQuery : DbQueryCollectionBase<UserModuleApprovalPath>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<UserModuleApprovalPathsCriteria> _request;
        private readonly UserModuleApprovalPathsCriteria _criteria;

        public GetUserModuleApprovalPathsQuery(
            AdministrationDbContext context,
            DbRequest<UserModuleApprovalPathsCriteria> dbRequest = null)
        {
            _context = context;
            _request = dbRequest;
            _criteria = dbRequest?.Criteria ?? new UserModuleApprovalPathsCriteria();
        }

        protected async override Task<IQueryable<UserModuleApprovalPath>> PerformQueryAsync()
        {
            var query = _context.UserModuleApprovalPaths
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    userApprovalPath => userApprovalPath.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.ModuleId.HasValue,
                    userApprovalPath => userApprovalPath.ModuleId.Equals(_criteria.ModuleId))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    userApprovalPath => userApprovalPath.UserId.Equals(_criteria.UserId))
                .ConditionalWhere(() => !_criteria.ApprovalPathIds.IsNullOrEmpty(),
                    userApprovalPath => _criteria.ApprovalPathIds.Contains(userApprovalPath.ApprovalPathId))

                .ConditionalInclude(() => _criteria.IncludeUser,
                    userApprovalPath => userApprovalPath.User)
                .ConditionalInclude(() => _criteria.IncludeModule,
                    userApprovalPath => userApprovalPath.Module)
                .ConditionalInclude(() => _criteria.IncludeApprovalPath,
                    userApprovalPath => userApprovalPath.ApprovalPath);

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
