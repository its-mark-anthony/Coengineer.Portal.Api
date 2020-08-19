using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRoleByCriteriaQuery : DbQueryBase<Role>
    {
        private readonly AdministrationDbContext _context;
        private readonly RoleCriteria _roleCriteria;

        public GetRoleByCriteriaQuery(AdministrationDbContext context, RoleCriteria roleCriteria)
        {
            _context = context;
            _roleCriteria = roleCriteria;
        }

        protected async override Task<Role> PerformQueryAsync()
        {
            var query = await _context.Roles
                .ConditionalWhere(() => _roleCriteria.Id.HasValue, 
                    role => role.Id.Equals(_roleCriteria.Id))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_roleCriteria.Name),
                    role => role.Name.Equals(_roleCriteria.Name))
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return query;
        }
    }
}
