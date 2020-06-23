using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetModulesQuery : DbQueryCollectionBase<Module>
    {
        private readonly DbRequest _request;
        private readonly AdministrationDbContext _context;

        public GetModulesQuery(
            AdministrationDbContext context,
            DbRequest request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<Module>> PerformQueryAsync()
            => await FilterEntitiesAsync(_context, _request);
    }
}
