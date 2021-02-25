using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetJobsQuery : DbQueryBase2<Job, JobsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetJobsQuery(AdministrationDbContext context, DbRequest<JobsCriteria> request)
            : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Job>> PerformQueryAsync()
        {
            var query = _context.Jobs
                .ConditionalWhere(() => Criteria.Id.HasValue, job => job.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => !string.IsNullOrEmpty(Criteria.InitiatorName),
                    job => job.CreatedBy.Equals(Criteria.InitiatorName))
                .ConditionalWhere(() => !string.IsNullOrEmpty(Criteria.Description),
                    job => job.Description.Contains(Criteria.Description))
                .ConditionalWhere(() => !string.IsNullOrEmpty(Criteria.CompanyName),
                    job => job.CompanyName.Contains(Criteria.CompanyName))
                .ConditionalWhere(() => Criteria.StartDate.HasValue,
                    project => project.StartDate >= Criteria.StartDate)
                .ConditionalWhere(() => Criteria.EndDate.HasValue,
                    project => project.EndDate <= Criteria.EndDate);

            return await Task.Run(() => query);
        }
    }
}
