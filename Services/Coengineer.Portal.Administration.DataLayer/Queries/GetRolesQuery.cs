using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRolesQuery : DbQueryCollectionBase<Role>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<RolesCriteria> _request;
        private readonly RolesCriteria _criteria;

        public GetRolesQuery(AdministrationDbContext context, DbRequest<RolesCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = _request.Criteria;
        }

        protected async override Task<IQueryable<Role>> PerformQueryAsync()
        {
            var query = _context.Roles
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    role => role.Id.Equals(_criteria.Id))
                .WherePropertyContains(
                    (_criteria.Name, role => role.Name),
                    (_criteria.Description, role => role.Description));

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
