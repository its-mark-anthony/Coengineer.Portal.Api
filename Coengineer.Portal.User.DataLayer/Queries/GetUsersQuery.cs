using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetUsersQuery : DbQueryCollectionBase<User>
    {
        private readonly UsersDbContext _context;

        public GetUsersQuery(UsersDbContext context)
        {
            _context = context;
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.Users
                    .Where(user => !user.IsDeleted)
                    .AsNoTracking()
            );
        }
    }
}
