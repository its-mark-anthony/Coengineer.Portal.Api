using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetUserQuery : DbQueryBase<User>
    {
        private readonly Guid _payloadId;
        private readonly UsersDbContext _context;

        public GetUserQuery(Guid payloadId, UsersDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<User> PerformQueryAsync()
        {
            return await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(user => !user.IsDeleted && user.Id == _payloadId);
        }
    }
}
