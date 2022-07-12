using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IProjectListQuery :
        IDbQuery2<EngineeringDbProjectDto, EngineeringDbProjectCriteria>
    { }

    public class ProjectListQuery :
        DbQueryBase2<EngineeringDbProjectDto, EngineeringDbProjectCriteria>,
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
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    device => device.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Name, project => project.Name),
                    (_criteria.Description, project => project.Description))
                .ConditionalWhere(() => _criteria.Deleted.HasValue,
                    project => project.Deleted.Equals(_criteria.Deleted.Value))
                .AsNoTracking();

            return query.Select(project => ProjectMapping.MapToProjectDto(project));
        }
    }

    public class EngineeringDbProjectCriteria : BaseFilterCriteria
    {
        public bool IncludeDetails { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool? Deleted { get; set; }
    }
}
