using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Job.DataLayer
{
    public class GetJobsQuery: DbQueryCollectionBase<Job>
    {
        private readonly JobDbContext _context;
        private readonly DbRequest<JobsCriteria> _request;
        private readonly JobsCriteria _criteria;

        public GetJobsQuery(JobDbContext context, DbRequest<JobsCriteria> request)
        {
            _context = context;
            _request = request ?? new DbRequest<JobsCriteria>();
            _criteria = _request.Criteria;
        }

        protected override async Task<IQueryable<Job>> PerformQueryAsync()
        {
            var query = _context.Jobs
                .ConditionalWhere(() => _criteria.Id.HasValue, job => job.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !string.IsNullOrEmpty(_criteria.InitiatorName),
                    job => job.CreatedBy.Equals(_criteria.InitiatorName))
                .ConditionalWhere(() => !string.IsNullOrEmpty(_criteria.Description),
                    job => job.Description.Contains(_criteria.Description))
                .ConditionalWhere(() => !string.IsNullOrEmpty(_criteria.CompanyName),
                    job => job.CompanyName.Contains(_criteria.CompanyName))
                .ConditionalWhere(() => _criteria.StartDate.HasValue,
                    project => project.StartDate >= _criteria.StartDate)
                .ConditionalWhere(() => _criteria.EndDate.HasValue,
                    project => project.EndDate <= _criteria.EndDate);

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
