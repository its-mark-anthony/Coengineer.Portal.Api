using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserByCriteriaQuery : DbQueryBase<User>
    {
        private readonly AdministrationDbContext _context;
        private readonly UserCriteria _userCriteria;

        public GetUserByCriteriaQuery(AdministrationDbContext context, UserCriteria userCriteria)
        {
            _context = context;
            _userCriteria = userCriteria;
        }

        protected async override Task<User> PerformQueryAsync()
        {
            var user = await _context.Users
                .Include(user => user.Company)
                .Include(user => user.Department)
                .Include(user => user.Position)
                .Include(user => user.UserRoles)
                    .ThenInclude(userRole => userRole.Role)
                        .ThenInclude(role => role.RolePermissions)
                            .ThenInclude(rolePermission => rolePermission.Permission)
                .ConditionalWhere(() => _userCriteria.Id.HasValue, 
                    user => user.Id.Equals(_userCriteria.Id))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_userCriteria.Email),
                    user => user.Email.Equals(_userCriteria.Email))
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (user == null) return user;

            user.UserRoles = user.UserRoles
                .Take(ApiConstants.MaximumDescendantsCount)
                .ToHashSet();

            return user;
        }
    }
}
