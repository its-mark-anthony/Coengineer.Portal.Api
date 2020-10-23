using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectsQuery : DbQueryCollectionBase<Project>
    {
        private readonly DbRequest _request;
        private readonly ProjectDbContext _context;

        public GetProjectsQuery(ProjectDbContext context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<Project>> PerformQueryAsync()
        {
            return await System.Threading.Tasks.Task.Run(() => {
                var projects = _context.Projects.AsQueryable()
                    .ApplyFiltering(_request.FilterQuery)
                    .OrderBy(project => project.DisplayOrder)
                    .AsQueryable();

                TotalCount = projects.Count();

                projects = projects
                    .ApplyPaging(_request.Paging)
                    .Include(project => project.Tasks)
                        .ThenInclude(task => task.Tasks)
                            .ThenInclude(task => task.Tasks)
                    .AsNoTracking();

                projects = projects
                    .AsEnumerable()
                    .Select(project =>
                    {
                        project.Tasks = project.Tasks
                            .Select(mainTask =>
                            {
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
                    })
                    .AsQueryable();

                return projects;
            });
        }
    }
}
