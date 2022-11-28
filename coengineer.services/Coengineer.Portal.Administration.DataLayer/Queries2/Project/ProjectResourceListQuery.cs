using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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
                .Include(project => project.ProjectResources)
                    .ThenInclude(resource => resource.User)
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    project => project.Id.Equals(_criteria.ProjectId.Value));

            var taskQuery = query.SelectMany(project => project.Tasks)
                .Where(task => task.ParentTask == null);

            return taskQuery
                .ConditionalWhere(() => !string.IsNullOrEmpty(_criteria.TaskName) &&
                taskQuery.Any(task => task.Name.Contains(_criteria.TaskName)),
                task => task.Name.Contains(_criteria.TaskName))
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
                        FullName = $"{resource.User.FirstName} {resource.User.LastName}"
                        //Title = resource.User.Position.Name,
                        //YearsOfExperience = resource.User.YearsOfExperience
                    }).ToArray()
                });
        }
    }

    public class ProjectResourceCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public string TaskName { get; set; }
    }
}
