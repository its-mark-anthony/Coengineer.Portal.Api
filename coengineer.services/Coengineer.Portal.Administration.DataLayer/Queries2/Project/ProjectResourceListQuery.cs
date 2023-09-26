using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectResourceListQuery :
        IDbQuery2<ProjectResourceSummaryDto, ProjectResourceCriteria>
    { }

    public class ProjectResourceListQuery :
        DbQueryBase2<ProjectResourceSummaryDto, ProjectResourceCriteria>,
        IProjectResourceListQuery
    {

        public ProjectResourceListQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectResourceSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Projects
                .AsNoTracking()
                .Include(project => project.Tasks)
                    .ThenInclude(task => task.TimesheetEntries)
                        .ThenInclude(entry => entry.TimesheetDaily)
                            .ThenInclude(daily => daily.Timesheet)
                .Include(project => project.ProjectResources)
                    .ThenInclude(resource => resource.User)
                // Filter by Tenant and Company
                .Where(project => project.TenantId == UserContext.TenantId &&
                    project.CompanyId == UserContext.CompanyId)
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    project => project.Id.Equals(_criteria.ProjectId.Value));

            var taskQuery = query.SelectMany(project => project.Tasks)
                .Where(task => task.ParentTask == null);

            return taskQuery
                .ConditionalWhereContains(
                (() => !string.IsNullOrEmpty(_criteria.TaskName),
                _criteria.TaskName, task => task.Name))
                .OrderBy(task => task.DisplayOrder)
                .Select(task => new ProjectResourceSummaryDto
                {
                    TaskId = task.Id,
                    TaskName = task.Name,
                    ProjectResources = query
                    .SelectMany(project => project.ProjectResources)
                    .Where(resource => resource.ProjectTaskId == task.Id)
                    .Select(resource => new ProjectResourceDto
                    {
                        Id = resource.Id,
                        UserId = resource.UserId,
                        FullName = $"{resource.User.FirstName} {resource.User.LastName}",
                        //Title = resource.User.Position.Name,
                        //YearsOfExperience = resource.User.YearsOfExperience
                    }).ToList()
                });
        }
    }

    public class ProjectResourceCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public string TaskName { get; set; }
    }
}
