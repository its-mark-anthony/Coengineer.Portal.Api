using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IJobListQuery :
        IDbQuery2<JobDto, JobsListCriteria>
    { }

    public class JobListQuery :
        DbQueryBase2<JobDto, JobsListCriteria>,
        IJobListQuery
    {

        public JobListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<JobDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Jobs
                .AsNoTracking()
                .Include(job => job.Tasks)
                .ConditionalWhere(() => _criteria.Id.HasValue, job => job.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !string.IsNullOrEmpty(_criteria.Title),
                    job => job.Information.Contains(_criteria.Title))
                .ConditionalWhere(() => !string.IsNullOrEmpty(_criteria.Information),
                    job => job.Information.Contains(_criteria.Information))
                .ConditionalWhere(() => !string.IsNullOrEmpty(_criteria.Description),
                    job => job.Description.Contains(_criteria.Description))
                .ConditionalWhere(() => _criteria.Type.HasValue,
                    job => job.Type == _criteria.Type)
                .ConditionalWhere(() => _criteria.CreatorId.HasValue,
                    job => job.CreatorId == _criteria.CreatorId)
                .ConditionalWhere(() => _criteria.StartDate.HasValue,
                    job => job.StartDate >= _criteria.StartDate)
                .ConditionalWhere(() => _criteria.EndDate.HasValue,
                    job => job.EndDate <= _criteria.EndDate)
                .Where(job => job.CompanyId == UserContext.CompanyId)
                .WherePropertyExists(_criteria.Statuses,
                    (source => source.Status, targetStatus => targetStatus));

            return query
                .Select(entity => JobMapping.MapToJobDto(entity));
        }
    }

    public class JobsListCriteria : BaseFilterCriteria
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Information { get; set; }
        public Instant? StartDate { get; set; }
        public Instant? EndDate { get; set; }
        public Guid? CreatorId { get; set; }
        public ICollection<JobStatus> Statuses { get; set; }
        public JobType? Type { get; set; }
    }
}
