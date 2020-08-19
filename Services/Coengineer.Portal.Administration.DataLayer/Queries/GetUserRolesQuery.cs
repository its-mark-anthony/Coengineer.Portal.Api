using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserRolesQuery : DbQueryCollectionBase<UserRole>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _userId;
        private readonly DbRequest _request;

        public GetUserRolesQuery(AdministrationDbContext context, Guid userId, DbRequest request)
        {
            _context = context;
            _userId = userId;
            _request = request;
        }

        protected async override Task<IQueryable<UserRole>> PerformQueryAsync()
        {
            var query = _context.UserRoles
                .Where(userRole => userRole.UserId.Equals(_userId));

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
