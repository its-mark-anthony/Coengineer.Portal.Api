using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectQuery : DbQueryBase<Project>
    {
        private readonly Guid _id;
        private readonly ProjectDbContext _context;

        public GetProjectQuery(Guid id, ProjectDbContext context)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<Project> PerformQueryAsync()
        {
            return await _context.Projects
                .Include(project => project.Tasks)
                .Include(project => project.ProjectManager)
                .AsNoTracking()
                .FirstOrDefaultAsync(project => project.Id.Equals(_id));
        }
    }
}
