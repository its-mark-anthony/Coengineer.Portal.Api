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
                    .ThenInclude(task => task.Tasks)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    task => Equals(task.Id, _criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    task => Equals(task.ProjectId, _criteria.ProjectId))
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (task == null) return task;

            // TODO: Replace this with Tree
            task.Tasks = task.Tasks
                .Select(secondLevelTask =>
                {
                    secondLevelTask.Tasks = secondLevelTask.Tasks
                        .AsQueryable()
                        .ToOrderedHashset(thirdLevelTask => thirdLevelTask.DisplayOrder)
                        .AsQueryable();
                    return secondLevelTask;
                })
                .AsQueryable()
                .ToOrderedHashset(secondLevelTask => secondLevelTask.DisplayOrder)
                .AsQueryable();

            return task;
        }
    }
}
