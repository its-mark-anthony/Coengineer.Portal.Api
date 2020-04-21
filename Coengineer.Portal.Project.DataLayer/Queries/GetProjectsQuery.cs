using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectsQuery : DbQueryCollectionBase<Project>
    {
        private readonly ProjectDbContext _context;

        public GetProjectsQuery(ProjectDbContext context)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Project>> PerformQueryAsync()
        {
            return await System.Threading.Tasks.Task.Run(() =>
                _context.Projects
                    .Where(project => !project.IsDeleted)
                    .AsNoTracking()
            );
        }
    }
}
