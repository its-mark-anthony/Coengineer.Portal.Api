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

        public GetUsersQuery(UsersDbContext context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.Users.AsQueryable()
                    .ApplyFiltering(_request.FilterQuery)
                    .ApplyPaging(_request.Paging)
                    .AsNoTracking()
            );
        }
    }
}
