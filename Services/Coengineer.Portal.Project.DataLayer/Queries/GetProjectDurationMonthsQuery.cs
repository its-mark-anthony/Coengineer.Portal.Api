using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectDurationMonthsQuery : DbQueryBase<ProjectDurationMonth, ProjectDurationMonthCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetProjectDurationMonthsQuery(
            ProjectDbContext context,
            Request<ProjectDurationMonthCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<ProjectDurationMonth>> PerformQueryAsync()
        {
            var durations = _context.ProjectDurationMonth
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    duration => duration.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    duration => duration.ProjectId.Equals(Criteria.ProjectId.Value))
                .AsNoTracking();

            return await System.Threading.Tasks.Task.Run(() => durations);
        }
    }
}
