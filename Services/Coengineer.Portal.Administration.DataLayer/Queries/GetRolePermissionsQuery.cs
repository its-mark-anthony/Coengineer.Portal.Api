using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRolePermissionsQuery : DbQueryCollectionBase<RolePermission>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<RolePermissionsCriteria> _request;

        public GetRolePermissionsQuery(
            AdministrationDbContext context, 
            DbRequest<RolePermissionsCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<RolePermission>> PerformQueryAsync()
        {
            var query = _context.RolePermissions
                .ConditionalInclude(() => _request.Criteria.IncludeRole,
                    rolePermission => rolePermission.Role)
                .ConditionalInclude(() => _request.Criteria.IncludePermissions,
                    rolePermission => rolePermission.Permission)
                .ConditionalWhere(() => _request.Criteria.RoleId.HasValue,
                    rolePermission => rolePermission.RoleId.Equals(_request.Criteria.RoleId));

            query = await FilterEntitiesAsync(query, _request);

            return query;
        }
    }
}
