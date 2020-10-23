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
