using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTasksQuery : DbQueryCollectionBase<Task>
    {
        private readonly DbRequest _request;
        private readonly ProjectDbContext _context;

        public GetTasksQuery(ProjectDbContext context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<Task>> PerformQueryAsync()
        {
            return await System.Threading.Tasks.Task.Run(() => {
                var query = _context.Tasks.AsQueryable()
                    .ApplyFiltering(_request.FilterQuery);
                TotalCount = query.Count();

                return query
                    .ApplyPaging(_request.Paging)
                    .AsNoTracking();
            });
        }
    }
}
