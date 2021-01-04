using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRolePermissionsQuery : DbQueryCollectionBase<RolePermission>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<RolePermissionsCriteria> _request;
        private readonly RolePermissionsCriteria _criteria;

        public GetRolePermissionsQuery(
            AdministrationDbContext context, 
            DbRequest<RolePermissionsCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = request?.Criteria ?? new RolePermissionsCriteria();
        }

        protected async override Task<IQueryable<RolePermission>> PerformQueryAsync()
        {
            var query = _context.RolePermissions
                .Include(rolePermission => rolePermission.Role)
                .Include(rolePermission => rolePermission.Permission)
                .ConditionalWhere(() => _criteria.RoleId.HasValue,
                    entity => entity.RoleId.Equals(_criteria.RoleId));

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
