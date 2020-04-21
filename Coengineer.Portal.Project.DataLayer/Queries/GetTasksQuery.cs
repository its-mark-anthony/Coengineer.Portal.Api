using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTasksQuery : DbQueryCollectionBase<Task>
    {
        private readonly ProjectDbContext _context;

        public GetTasksQuery(ProjectDbContext context)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Task>> PerformQueryAsync()
        {
            return await System.Threading.Tasks.Task.Run(() =>
                _context.Tasks
                    .Where(task => !task.IsDeleted)
                    .AsNoTracking()
            );
        }
    }
}
