using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectQuery : DbQueryBase<Project>
    {
        private readonly ProjectCriteria _criteria;
        private readonly ProjectDbContext _context;

        public GetProjectQuery(ProjectDbContext context, ProjectCriteria criteria)
        {
            _criteria = criteria;
            _context = context;
        }

        protected override async Task<Project> PerformQueryAsync()
        {
            var project = await _context.Projects
                .Include(project => project.Tasks)
                    .ThenInclude(task => task.Tasks)
                        .ThenInclude(task => task.Tasks)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    project => project.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Name),
                    project => project.Name.Equals(_criteria.Name))
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (project == null) return project;

            project.Tasks = project.Tasks
                .Select(mainTask => {
                    mainTask.Tasks = mainTask.Tasks
                        .Select(lastTask =>
                        {
                            lastTask.Tasks = lastTask.Tasks
                                .AsQueryable()
                                .ToOrderedHashset(task => task.DisplayOrder);

                            return lastTask;
                        })
                        .AsQueryable()
                        .ToOrderedHashset(task => task.DisplayOrder);
                     
                    return mainTask;
                })
                .AsQueryable()
                .ToOrderedHashset(task => task.DisplayOrder)
                .AsQueryable();

            return project;
        }
    }
}
