using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectQuery : DbQueryBase<Project>
    {
        private readonly Guid _id;
        private readonly ProjectsDbContext _context;

        public GetProjectQuery(Guid id, ProjectsDbContext context)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<Project> PerformQueryAsync()
        {
            return await _context.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(project => project.Id.Equals(_id));
        }
    }
}
