using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTasksQuery : DbQueryBase<Task, TasksCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetTasksQuery(
            ProjectDbContext context,
            Request<TasksCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Task>> PerformQueryAsync()
        {
            // TODO: Replace Multiple Include..ThenInclude
            var tasks = _context.Tasks
                .Include(task => task.Tasks)
                    .ThenInclude(task => task.Tasks)
                        .ThenInclude(task => task.Tasks)
                            .ThenInclude(task => task.Tasks)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    task => task.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    task => task.ProjectId.Equals(Criteria.ProjectId.Value))
                .ConditionalWhere(() => !Criteria.ProjectIds.IsNullOrEmpty(),
                    task => task.ProjectId.HasValue && Criteria.ProjectIds.Contains(task.ProjectId.Value))
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    task => Criteria.Ids.Contains(task.Id))
                .AsNoTracking();

            return await System.Threading.Tasks.Task.Run(() => tasks);
        }

        // TODO: Remove this once LoadTreeEntity() is completed
        private IEnumerable<Task> LoadTasks(IEnumerable<Task> tasks)
        {
            var treeTasks = tasks
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<Task>(
                        SortOrder.Ascending,
                        property => property.Name))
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
