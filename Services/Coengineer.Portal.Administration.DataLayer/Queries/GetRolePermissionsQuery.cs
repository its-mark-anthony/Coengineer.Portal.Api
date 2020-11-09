using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRolePermissionsQuery : DbQueryCollectionBase<RolePermission>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _roleId;
        private readonly DbRequest _request;

        public GetRolePermissionsQuery(AdministrationDbContext context, Guid roleId, DbRequest request)
        {
            _context = context;
            _roleId = roleId;
            _request = request;
        }

        protected async override Task<IQueryable<RolePermission>> PerformQueryAsync()
        {
            var query = _context.RolePermissions
                .Include(rolePermission => rolePermission.Role)
                .Include(rolePermission => rolePermission.Permission)
                .Where(rolePermission => rolePermission.RoleId.Equals(_roleId));

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
