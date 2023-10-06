using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportOptionTaskQuery :
        IDbQuery2<ProjectTaskDto, ReportOptionTaskCriteria>
    { }

    public class ReportOptionTaskQuery :
        DbQueryBase2<ProjectTaskDto, ReportOptionTaskCriteria>,
        IReportOptionTaskQuery
    {

        public ReportOptionTaskQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectTaskDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var projects = context.Projects.AsNoTracking()
                .Where(project => project.TenantId == UserContext.TenantId &&
                    project.CompanyId == UserContext.CompanyId);

            var query = context.ProjectTasks.AsNoTracking()
                .Include(task => task.ParentTask)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    task => task.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    task => _criteria.Ids.Contains(task.Id))
                .Where(task => projects.Any(project => project.Id == task.ProjectId) 
                    && task.ParentTaskId.HasValue);

            return query
                .OrderBy(entity => entity.Name)
                .Select(task => new ProjectTaskDto
                {
                    Id = task.Id,
                    Name = task.ParentTask != null ? task.ParentTask.Name + " - " + task.Name  : task.Name,
                });
        }
    }

    public class ReportOptionTaskCriteria : BaseFilterCriteria
    {
    }
}
