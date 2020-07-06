using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRoleByNameQuery : DbQueryBase<Role>
    {
        private readonly string _roleName;
        private readonly AdministrationDbContext _context;

        public GetRoleByNameQuery(AdministrationDbContext context, string roleName)
        {
            _context = context;
            _roleName = roleName;
        }

        protected async override Task<Role> PerformQueryAsync()
        {
            var query = await _context.Roles
                .Where(role => role.Name.Equals(_roleName))
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return query;
        }
    }
}
