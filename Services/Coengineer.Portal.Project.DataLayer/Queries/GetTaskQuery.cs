using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTaskQuery : DbQueryBase<Task>
    {
        private readonly ProjectTaskCriteria _criteria;
        private readonly ProjectDbContext _context;

        public GetTaskQuery(
            ProjectDbContext context,
            ProjectTaskCriteria criteria)
        {
            _context = context;
            _criteria = criteria;
        }

        protected override async Task<Task> PerformQueryAsync()
        {
            var task = await _context.Tasks
                .Include(task => task.Tasks)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    task => Equals(task.Id, _criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    task => Equals(task.ProjectId, _criteria.ProjectId))
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (task == null) return task;

            task.Tasks = LoadTasks(task.Tasks);

            return task;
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
