using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTaskQuery : DbQueryBase<Task>
    {
        private readonly Guid _id;
        private readonly ProjectDbContext _context;

        public GetTaskQuery(Guid id, ProjectDbContext context)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<Task> PerformQueryAsync()
        {
            return await _context.Tasks
                .AsNoTracking()
                .FirstOrDefaultAsync(task => !task.IsDeleted && task.Id.Equals(_id));
        }
    }
}
