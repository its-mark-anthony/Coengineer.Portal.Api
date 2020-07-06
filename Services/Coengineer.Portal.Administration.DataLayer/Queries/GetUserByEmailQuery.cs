using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserByEmailQuery : DbQueryBase<User>
    {
        private readonly string _userEmail;
        private readonly AdministrationDbContext _context;

        public GetUserByEmailQuery(AdministrationDbContext context, string userEmail)
        {
            _context = context;
            _userEmail = userEmail;
        }

        protected async override Task<User> PerformQueryAsync()
        {
            var query = await _context.Users
                .Where(role => role.Email.Equals(_userEmail))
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
