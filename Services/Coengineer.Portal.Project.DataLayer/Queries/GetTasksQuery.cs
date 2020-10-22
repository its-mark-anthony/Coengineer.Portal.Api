using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTasksQuery : DbQueryCollectionBase<Task>
    {
        private readonly Guid _projectId;
        private readonly DbRequest _request;
        private readonly ProjectDbContext _context;

        public GetTasksQuery(
            ProjectDbContext context,
            DbRequest request,
            Guid projectId)
        {
            _projectId = projectId;
            _request = request;
            _context = context;
        }

        protected override async Task<IQueryable<Task>> PerformQueryAsync()
        {
            return await System.Threading.Tasks.Task.Run(() =>
            {
                var tasks = _context.Tasks
                    .Where(task => Equals(task.ProjectId, _projectId))
                    .ApplyFiltering(_request.FilterQuery)
                    .OrderBy(task => task.DisplayOrder)
                    .AsQueryable();

                TotalCount = tasks.Count();

                tasks = tasks
                    .ApplyPaging(_request.Paging)
                    .Include(task => task.Tasks)
                        .ThenInclude(task => task.Tasks)
                    .AsNoTracking();

                // TODO: Replace this with Tree
                tasks = tasks
                    .AsEnumerable()
                    .Select(secondLevelTask =>
                    {
                        secondLevelTask.Tasks = secondLevelTask.Tasks
                            .AsEnumerable()
                            .Select(thirdLevelTask =>
                            {
                                thirdLevelTask.Tasks = thirdLevelTask.Tasks
                                    .AsQueryable()
                                    .ToOrderedHashset(thirdLevelTask => thirdLevelTask.DisplayOrder)
                                    .AsQueryable();
                                return thirdLevelTask;
                            })
                            .AsQueryable()
                            .ToOrderedHashset(secondLevelTask => secondLevelTask.DisplayOrder)
                            .AsQueryable();
                        return secondLevelTask;
                    })
                    .AsQueryable()
                    .ToOrderedHashset(firstLevelTask => firstLevelTask.DisplayOrder)
                    .AsQueryable();

                return tasks;
            });
        }
    }
}
