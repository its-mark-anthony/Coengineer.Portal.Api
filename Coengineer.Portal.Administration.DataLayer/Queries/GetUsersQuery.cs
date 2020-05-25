using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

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
            return await Task.Run(() => {
                var query = _context.Users.AsQueryable()
                    .ApplyFiltering(_request.FilterQuery);
                TotalCount = query.Count();

                return query
                    .ApplyPaging(_request.Paging)
                    .AsNoTracking();
            });
        }
    }
}
