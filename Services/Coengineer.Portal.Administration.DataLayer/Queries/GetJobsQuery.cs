using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetJobsQuery : DbQueryBase<Job, JobsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetJobsQuery(
            AdministrationDbContext context, 
            Request<JobsCriteria> request)
            : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Job>> PerformQueryAsync()
        {
            var query = _context.Jobs
                .Include(job => job.Tasks)
                .ConditionalWhere(() => Criteria.Id.HasValue, job => job.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => !string.IsNullOrEmpty(Criteria.InitiatorName),
                    job => job.CreatedBy.Equals(Criteria.InitiatorName))
                .ConditionalWhere(() => !string.IsNullOrEmpty(Criteria.Description),
                    job => job.Description.Contains(Criteria.Description))
                .ConditionalWhere(() => Criteria.StartDate.HasValue,
                    project => project.StartDate >= Criteria.StartDate)
                .ConditionalWhere(() => Criteria.EndDate.HasValue,
                    project => project.EndDate <= Criteria.EndDate)

                .WherePropertyExists(Criteria.Statuses,
                    (source => source.Status, targetStatus => targetStatus));

            return await Task.Run(() => query);
        }
    }
}
