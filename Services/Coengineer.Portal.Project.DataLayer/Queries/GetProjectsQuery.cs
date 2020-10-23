using System.Collections.Generic;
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
                var projects = _context.Projects
                    .ApplyFiltering(_request.FilterQuery)
                    .OrderBy(project => project.DisplayOrder)
                    .AsQueryable();

                TotalCount = projects.Count();

                projects = projects
                    .ApplyPaging(_request.Paging)
                    .Include(project => project.Tasks)
                    .AsNoTracking();

                projects = projects
                    .AsQueryable()
                    .ToOrderedHashset(project => project.DisplayOrder)
                    .Select(project =>
                    {
                        project.Tasks = LoadTasks(project.Tasks);
                        return project;
                    })
                    .AsQueryable();

                return projects;
            });
        }

        // TODO: Remove this once LoadTreeEntity() is completed
        private IEnumerable<Task> LoadTasks(IEnumerable<Task> tasks)
        {
            var treeTask = tasks
                .AsQueryable()
                .ToOrderedHashset(a => a.DisplayOrder)
                .AsQueryable();

            foreach (var task in treeTask)
            {
                var subTasks = _context.Tasks.Where(a => a.ParentTaskId == task.Id);
                task.Tasks = LoadTasks(subTasks);
            }

            return treeTask;
        }
    }
}
