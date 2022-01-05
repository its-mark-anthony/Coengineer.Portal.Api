using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRolePermissionsQuery : DbQueryBase<RolePermission, RolePermissionsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetRolePermissionsQuery(
            AdministrationDbContext context, 
            Request<RolePermissionsCriteria> request)
                : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<RolePermission>> PerformQueryAsync()
        {
            var query = _context.RolePermissions
                .ConditionalInclude(() => Criteria.IncludeRole,
                    rolePermission => rolePermission.Role)
                .ConditionalInclude(() => Criteria.IncludePermissions,
                    rolePermission => rolePermission.Permission)
                .ConditionalWhere(() => Criteria.RoleId.HasValue,
                    rolePermission => rolePermission.RoleId.Equals(Criteria.RoleId));

            return await Task.Run(() => query);
        }
    }
}
