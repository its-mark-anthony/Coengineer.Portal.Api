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
        private readonly ProjectDbContext _context;
        private readonly DbRequest<ProjectsCriteria> _request;

        public GetProjectsQuery(ProjectDbContext context, DbRequest<ProjectsCriteria> request)
        {
            _context = context;
            _request = request ?? new DbRequest<ProjectsCriteria>();
        }

        protected override async Task<IQueryable<Project>> PerformQueryAsync()
        {
            var query = _context.Projects
                .ConditionalInclude(() => _request.Criteria.IncludeTasks,
                    project => project.Tasks)
                
                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    project => project.Id.Equals(_request.Criteria.Id.Value))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_request.Criteria.Name),
                    project => project.Name.Equals(_request.Criteria.Name))

                .AsNoTracking();

            if (_request.Criteria.SortProjects)
            {
                query = query
                    .OrderBy(project => project.DisplayOrder)
                    .ToHashSet()
                    .AsQueryable();
            }

            if (_request.Criteria.IncludeTasks && _request.Criteria.SortTasks)
            {
                query = query
                    .AsEnumerable()
                    .Select(project =>
                    {
                        project.Tasks = LoadTasks(project.Tasks);
                        return project;
                    })
                    .AsQueryable();
            }

            return await System.Threading.Tasks.Task.Run(() => { return query; });
        }

        // TODO: Remove this once LoadTreeEntity() is completed
        private IEnumerable<Task> LoadTasks(IEnumerable<Task> tasks)
        {
            var treeTasks = tasks
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<Task>(
                        SortOrder.Ascending,
                        property => property.DisplayOrder))
                .ToHashSet();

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
