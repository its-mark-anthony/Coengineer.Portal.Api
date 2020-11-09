using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUsersQuery : DbQueryCollectionBase<User>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest _request;

        public GetUsersQuery(AdministrationDbContext context, DbRequest request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            var query = (await FilterEntitiesAsync(_context, _request))
                .Include(user => user.Company)
                .Include(user => user.Position);
            return query;
        }
    }
}
