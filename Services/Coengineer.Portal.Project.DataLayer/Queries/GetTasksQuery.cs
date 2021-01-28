using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTasksQuery : DbQueryCollectionBase<Task>
    {
        private readonly DbRequest<TasksCriteria> _request;
        private readonly ProjectDbContext _context;

        public GetTasksQuery(
            ProjectDbContext context,
            DbRequest<TasksCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected override async Task<IQueryable<Task>> PerformQueryAsync()
        {
            var tasks = _context.Tasks
                .ConditionalInclude(() => _request.Criteria.IncludeTasks,
                    task => task.Tasks)

                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    task => task.Id.Equals(_request.Criteria.Id.Value))
                .ConditionalWhere(() => _request.Criteria.ProjectId.HasValue,
                    task => task.ProjectId.Equals(_request.Criteria.ProjectId.Value))
                .ConditionalWhere(() => !_request.Criteria.Ids.IsNullOrEmpty(),
                    task => _request.Criteria.Ids.Contains(task.Id))

                .AsNoTracking();

            tasks = await FilterEntitiesAsync(tasks, _request);

            if (_request.Criteria.IncludeTasks && _request.Criteria.SortTasks)
            {
                tasks = LoadTasks(tasks)
                    .AsQueryable();
            }

            return tasks;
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
                .AsNoTracking()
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
