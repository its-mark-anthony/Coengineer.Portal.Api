using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetJobsQuery : DbQueryBase<Job, JobsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetJobsQuery(
            AdministrationDbContext context,
            Request<JobsCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Job>> PerformQueryAsync()
        {
            var query = _context.Jobs
                .Include(job => job.Tasks)
                .ConditionalWhere(() => Criteria.Id.HasValue, job => job.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => !string.IsNullOrEmpty(Criteria.Title),
                    job => job.Information.Contains(Criteria.Title))
                .ConditionalWhere(() => !string.IsNullOrEmpty(Criteria.Information),
                    job => job.Information.Contains(Criteria.Information))
                .ConditionalWhere(() => !string.IsNullOrEmpty(Criteria.Description),
                    job => job.Description.Contains(Criteria.Description))
                .ConditionalWhere(() => Criteria.Type.HasValue,
                    job => job.Type == Criteria.Type)
                .ConditionalWhere(() => Criteria.CreatorId.HasValue,
                    job => job.CreatorId == Criteria.CreatorId)
                .ConditionalWhere(() => Criteria.StartDate.HasValue,
                    job => job.StartDate >= Criteria.StartDate)
                .ConditionalWhere(() => Criteria.EndDate.HasValue,
                    job => job.EndDate <= Criteria.EndDate)

                .WherePropertyExists(Criteria.Statuses,
                    (source => source.Status, targetStatus => targetStatus));

            return await Task.Run(() => query);
        }
    }
}
