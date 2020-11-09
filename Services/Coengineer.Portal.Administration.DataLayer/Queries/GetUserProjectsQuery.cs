using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserProjectsQuery : DbQueryCollectionBase<UserProject>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _userId;
        private readonly DbRequest _request;

        public GetUserProjectsQuery(AdministrationDbContext context, Guid userId, DbRequest request)
        {
            _context = context;
            _userId = userId;
            _request = request;
        }

        protected async override Task<IQueryable<UserProject>> PerformQueryAsync()
        {
            var query = _context.UserProjects
                .Where(userProject => userProject.UserId.Equals(_userId))
                .Include(userProject => userProject.User);

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
