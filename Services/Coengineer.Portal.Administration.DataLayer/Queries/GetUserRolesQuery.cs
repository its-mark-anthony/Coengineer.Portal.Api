using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserRolesQuery : DbQueryBase<UserRole, UserRolesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUserRolesQuery(
            AdministrationDbContext context, 
            Request<UserRolesCriteria> request)
                : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<UserRole>> PerformQueryAsync()
        {
            var query = _context.UserRoles
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(Criteria.UserId))
                .ConditionalWhere(() => Criteria.RoleId.HasValue,
                    entity => entity.RoleId.Equals(Criteria.RoleId))

                .ConditionalInclude(() => Criteria.IncludeRole,
                    userRole => userRole.Role)
                .ConditionalInclude(() => Criteria.IncludeUser,
                    userRole => userRole.User)

                .AsNoTracking();

            return await Task.Run(() => query);
        }
    }
}
