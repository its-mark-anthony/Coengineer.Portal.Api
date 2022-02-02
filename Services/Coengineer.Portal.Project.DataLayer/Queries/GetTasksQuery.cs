using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTasksQuery : DbQueryBase<Task, ProjectTasksCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetTasksQuery(
            ProjectDbContext context,
            Request<ProjectTasksCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Task>> PerformQueryAsync()
        {
            // Note: Project Id exist on each Task, therefore all task related to the Project can be obtained.
            // Best to use RetrieveTaskTreeByProjectId instead of calling the GetTasksQuery directly.
            var tasks = _context.Tasks
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    task => task.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    task => task.ProjectId.Equals(Criteria.ProjectId.Value))
                .AsNoTracking();

            return await System.Threading.Tasks.Task.Run(() => tasks);
        }
    }
}
