using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IProjectListQuery :
        IDbQuery2<EngineeringDbProjectDto, ProjectCriteria>
    { }

    public class ProjectListQuery :
        DbQueryBase2<EngineeringDbProjectDto, ProjectCriteria>,
        IProjectListQuery
    {
        public ProjectListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<EngineeringDbProjectDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.Projects
                .ConditionalInclude(() => _criteria.IncludeDetails, project => project.Devices)
                .ConditionalInclude(() => _criteria.IncludeDetails, project => project.Cables)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    device => device.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Name, project => project.Name),
                    (_criteria.Description, project => project.Description))
                .ConditionalWhere(() => _criteria.IsDeleted.HasValue,
                    project => project.IsDeleted.Equals(_criteria.IsDeleted.Value))
                .ConditionalWhere(() => !(_criteria.ShowDeleted.HasValue && _criteria.ShowDeleted.Value) &&
                 !(_criteria.IsDeleted.HasValue && _criteria.IsDeleted.Value),
                    project => !project.IsDeleted)
                .AsNoTracking();

            return query.Select(project => ProjectMapping.MapToProjectDto(project));
        }
    }

    public class ProjectCriteria : BaseFilterCriteria
    {
        public bool IncludeDetails { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? ShowDeleted { get; set; }
    }
}
