using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetProjectManagersQuery : DbQueryCollectionBase<ProjectManager>
    {
        private readonly DbRequest<ProjectManagersCriteria> _request;
        private readonly AdministrationDbContext _context;

        public GetProjectManagersQuery(
            AdministrationDbContext context,
            DbRequest<ProjectManagersCriteria> request)
        {
            _request = request;
            _context = context;
        }

        protected async override Task<IQueryable<ProjectManager>> PerformQueryAsync()
        {
            var query = await FilterEntitiesAsync(_context, _request);

            return query
                .Include(projectManager => projectManager.User)
                .Include(projectManager => projectManager.UserProjectManagers);
        }
    }
}
