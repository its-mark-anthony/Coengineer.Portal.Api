using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTasksQuery : DbQueryCollectionBase<Task>
    {
        private readonly DbRequest<TasksCriteria> _request;
        private readonly ProjectDbContext _context;
        private readonly TasksCriteria _criteria;

        public GetTasksQuery(
            ProjectDbContext context,
            DbRequest<TasksCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = request?.Criteria ?? new TasksCriteria();
        }

        protected override async Task<IQueryable<Task>> PerformQueryAsync()
        {
            return await System.Threading.Tasks.Task.Run(() =>
            {
                var tasks = _context.Tasks
                    .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                        task => Equals(task.ProjectId, _criteria.ProjectId))
                    .ApplyFiltering(_request.QueryCriteria)
                    .OrderBy(task => task.DisplayOrder)
                    .AsQueryable();

                TotalCount = tasks.Count();

                tasks = tasks
                    .ApplyPaging(_request.Paging)
                    .AsNoTracking();

                tasks = LoadTasks(tasks)
                    .AsQueryable();

                return tasks;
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
