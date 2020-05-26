using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTasksByIdListQuery : DbQueryCollectionBase<Task>
    {
        private readonly IEnumerable<Guid> _payload;
        private readonly ProjectDbContext _context;

        public GetTasksByIdListQuery(
            IEnumerable<Guid> payload,
            ProjectDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<IQueryable<Task>> PerformQueryAsync()
        {
            return await System.Threading.Tasks.Task.Run(() => {
                var query = _context.Tasks
                    .AsNoTracking()
                    .Where(entity => _payload.Contains(entity.Id));
                TotalCount = query.Count();

                return query;
            });
        }
    }
}
