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
        private readonly UserRolesCriteria _criteria;
        private readonly DbRequest<UserRolesCriteria> _request;

        public GetUserRolesQuery(
            AdministrationDbContext context, 
            DbRequest<UserRolesCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = request?.Criteria ?? new UserRolesCriteria();
        }

        protected async override Task<IQueryable<UserRole>> PerformQueryAsync()
        {
            var query = _context.UserRoles
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(_criteria.UserId))
                .Include(userRole => userRole.Role)
                .Include(userRole => userRole.User);

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
