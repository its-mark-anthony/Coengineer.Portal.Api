using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportOptionProjectQuery :
        IDbQuery2<ProjectDto, ReportOptionProjectCriteria>
    { }

    public class ReportOptionProjectQuery :
        DbQueryBase2<ProjectDto, ReportOptionProjectCriteria>,
        IReportOptionProjectQuery
    {

        public ReportOptionProjectQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Projects.AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    project => project.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    project => _criteria.Ids.Contains(project.Id))
                // Filter by Tenant and Company
                .Where(project => project.TenantId == UserContext.TenantId &&
                    project.CompanyId == UserContext.CompanyId);

            return query
                .OrderBy(entity => entity.Status)
                .ThenBy(entity => entity.Name)
                .Select(project => new ProjectDto
                {
                    Id = project.Id,
                    Name = project.Name,
                });
        }
    }

    public class ReportOptionProjectCriteria : BaseFilterCriteria
    {
    }
}
