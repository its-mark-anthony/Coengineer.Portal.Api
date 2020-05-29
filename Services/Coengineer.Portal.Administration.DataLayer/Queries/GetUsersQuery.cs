using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUsersQuery : DbQueryCollectionBase<User>
    {
        private readonly DbRequest _request;
        private readonly AdministrationDbContext _context;

        public GetUsersQuery(AdministrationDbContext context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            return await FilterEntitiesAsync(_context, _request);
        }
    }
}
