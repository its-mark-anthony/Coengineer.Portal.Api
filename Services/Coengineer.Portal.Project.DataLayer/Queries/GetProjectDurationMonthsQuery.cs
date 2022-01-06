using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectDurationMonthsQuery : DbQueryBase<DurationMonth, ProjectDurationMonthCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetProjectDurationMonthsQuery(
            ProjectDbContext context,
            Request<ProjectDurationMonthCriteria> request)
            : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<DurationMonth>> PerformQueryAsync()
        {
            var durations = _context.DurationMonths
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    duration => duration.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    duration => duration.ProjectId.Equals(Criteria.ProjectId.Value))
                .AsNoTracking();

            return await System.Threading.Tasks.Task.Run(() => durations);
        }
    }
}
