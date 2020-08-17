using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserByIdQuery : DbQueryBase<User>
    {
        private readonly Guid _userId;
        private readonly AdministrationDbContext _context;

        public GetUserByIdQuery(AdministrationDbContext context, Guid userId)
        {
            _context = context;
            _userId = userId;
        }

        protected async override Task<User> PerformQueryAsync()
        {
            var query = await _context.Users
                .Where(role => role.Id.Equals(_userId))
                .Include(user => user.Company)
                .Include(user => user.Department)
                .Include(user => user.Position)
                .Include(user => user.UserRoles)
                    .ThenInclude(userRole => userRole.Role)
                        .ThenInclude(role => role.RolePermissions)
                            .ThenInclude(rolePermission => rolePermission.Permission)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return query;
        }
    }
}
