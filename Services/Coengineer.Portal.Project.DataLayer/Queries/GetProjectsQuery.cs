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
                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    entity => entity.Id.Equals(_request.Criteria.Id))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_request.Criteria.Name),
                    entity => entity.Name.Contains(_request.Criteria.Name));

            TotalCount = query.Count();
            query = query
                .ApplyPaging(_request.Paging)
                .IncludeOrderByCollection(
                    new OrderByCollection<Project>(
                        SortOrder.Ascending,
                        entity => entity.DisplayOrder))
                .AsNoTracking();

            // Load all the tasks tree
            if (_request.Criteria.IncludeTasks)
            {
                query = query.AsEnumerable().Select(project =>
                {
                    project.Tasks = LoadTasks(project.Tasks);
                    return project;
                }).AsQueryable();
            }

            return await System.Threading.Tasks.Task.Run(() => query);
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
