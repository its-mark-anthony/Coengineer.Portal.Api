using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRolesQuery : DbQueryCollectionBase<Role>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<RolesCriteria> _request;

        public GetRolesQuery(AdministrationDbContext context, DbRequest<RolesCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<Role>> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var query = _context.Roles
                    .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                        role => role.Id.Equals(_request.Criteria.Id))
                    .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_request.Criteria.Name),
                        role => role.Name.Equals(_request.Criteria.Name))
                    .AsNoTracking();

                return query;
            });
        }
    }
}
