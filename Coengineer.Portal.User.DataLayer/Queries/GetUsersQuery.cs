using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetUsersQuery : DbQueryCollectionBase<User>
    {
        private readonly DbRequest _request;
        private readonly UsersDbContext _context;

        public GetUsersQuery(DbRequest request, UsersDbContext context)
        {
            _request = request;
            _context = context;
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.Users.AsQueryable()
                    .SelectPage(_request.Paging)
                    .AsNoTracking()
            );
        }
    }
}
