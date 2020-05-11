using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserQuery : DbQueryBase<User>
    {
        private readonly Guid _payloadId;
        private readonly AdministrationDbContext _context;

        public GetUserQuery(Guid payloadId, AdministrationDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<User> PerformQueryAsync()
        {
            return await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(user => user.Id == _payloadId);
        }
    }
}
