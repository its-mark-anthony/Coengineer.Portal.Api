using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserRoleByCriteriaQuery : DbQueryBase<UserRole>
    {
        private readonly AdministrationDbContext _context;
        private readonly UserRoleCriteria _criteria;

        public GetUserRoleByCriteriaQuery(AdministrationDbContext context, UserRoleCriteria criteria)
        {
            _context = context;
            _criteria = criteria;
        }

        protected async override Task<UserRole> PerformQueryAsync()
        {
            var query = await _context.UserRoles
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(_criteria.UserId))
                .ConditionalWhere(() => _criteria.RoleId.HasValue,
                    entity => entity.RoleId.Equals(_criteria.RoleId))
                .Include(userRole => userRole.Role)
                .Include(userRole => userRole.User)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return query;
        }
    }
}
