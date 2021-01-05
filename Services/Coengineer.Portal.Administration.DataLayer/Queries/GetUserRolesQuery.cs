using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserRolesQuery : DbQueryCollectionBase<UserRole>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<UserRolesCriteria> _request;

        public GetUserRolesQuery(
            AdministrationDbContext context, 
            DbRequest<UserRolesCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<UserRole>> PerformQueryAsync()
        {
            var query = _context.UserRoles
                .ConditionalWhere(() => _request.Criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(_request.Criteria.UserId))
                .ConditionalWhere(() => _request.Criteria.RoleId.HasValue,
                    entity => entity.RoleId.Equals(_request.Criteria.RoleId))

                .ConditionalInclude(() => _request.Criteria.IncludeRole,
                    userRole => userRole.Role)
                .ConditionalInclude(() => _request.Criteria.IncludeUser,
                    userRole => userRole.User)

                .AsNoTracking();

            query = await FilterEntitiesAsync(query, _request);

            return query;
        }
    }
}
