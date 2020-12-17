using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectsQuery : DbQueryCollectionBase<Project>
    {
        private readonly DbRequest _request;
        private readonly ProjectCriteria _criteria;
        private readonly ProjectDbContext _context;

        public GetProjectsQuery(ProjectDbContext context, DbRequest request, ProjectCriteria criteria)
        {
            _context = context;
            _request = request ?? new DbRequest();
            _criteria = criteria;
        }

        protected override async Task<IQueryable<Project>> PerformQueryAsync()
        {
            return await System.Threading.Tasks.Task.Run(() => {
                var projects = _context.Projects
                    .ApplyFiltering(_request.FilterQuery)
                    .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                        project => _criteria.Ids.Contains(project.Id))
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
            var treeTasks = tasks
                .AsQueryable()
                .ToOrderedHashset(task => task.DisplayOrder)
                .AsQueryable();

            foreach (var treeTask in treeTasks)
            {
                var subTasks = _context.Tasks
                    .Where(task => task.ParentTaskId == treeTask.Id)
                    .AsNoTracking();
                treeTask.Tasks = LoadTasks(subTasks);
            }

            return treeTasks;
        }
    }
}
