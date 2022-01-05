using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserIdentityQuery : DbQueryBase<User>
    {
        private readonly AdministrationDbContext _context;
        private readonly string _userEmail;

        public GetUserIdentityQuery(
            AdministrationDbContext context,
            string userEmail)
            : base(context.UserContextService)
        {
            _context = context;
            _userEmail = userEmail;
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            var userQuery = _context.Users
                .Where(user => user.Email.Equals(_userEmail))

                .Include(user => user.Company)
                .Include(user => user.Department)
                .Include(user => user.Position)
                .Include(user => user.UserRoles)
                    .ThenInclude(userRole => userRole.Role)
                        .ThenInclude(role => role.RolePermissions)
                            .ThenInclude(rolePermission => rolePermission.Permission)
                .AsNoTracking();

            return await Task.Run(() => userQuery);
        }
    }
}
