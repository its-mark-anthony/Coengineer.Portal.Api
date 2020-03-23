using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectsQuery : DbQueryCollectionBase<Project>
    {
        private readonly DbRequest _request;
        private readonly ProjectsDbContext _context;

        public GetProjectsQuery(DbRequest request, ProjectsDbContext context)
        {
            _request = request;
            _context = context;
        }

        protected override async Task<IQueryable<Project>> PerformQueryAsync()
        {
            // TODO (jedds): Add actual dynamic filtering
            return await Task.Run(() =>
                _context.Projects.AsQueryable()
                    .SelectPage(_request.Paging)
                    .AsNoTracking());
        }
    }
}
