using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectUtilisationQuery :
        IDbQuery2<ProjectUtilisationQueryResult, ProjectUtilisationQueryFilter>
    { }

    public class ProjectUtilisationQuery :
        DbQueryBase2<ProjectUtilisationQueryResult, ProjectUtilisationQueryFilter>,
        IProjectUtilisationQuery
    {

        public ProjectUtilisationQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectUtilisationQueryResult> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var dateRanges = new List<DateOnlyRange>();
            if (!_criteria.TargetMonths.IsNullOrEmpty())
                dateRanges = MonthlyTypeUtility.ConvertToDateOnlyRanges(_criteria.TargetMonths);

            var projects = context.Projects.AsNoTracking()
                .Include(p => p.Tasks)
                .Where(p => p.TenantId == UserContext.TenantId && p.CompanyId == UserContext.CompanyId);

            var filteredProjects = _criteria.ProjectIds ?? new List<Guid>();
            if (_criteria.ShowFavoriteProjectsData.HasValue &&
                _criteria.ShowFavoriteProjectsData.Value)
            {
                // Filter by Favorites
                var projectUserFavorites = context.ProjectUserFavorites.AsNoTracking()
                    .Where(entity => entity.UserId == UserContext.UserId)
                    .Select(entity => entity.ProjectId);

                filteredProjects.AddRange(projectUserFavorites);
                filteredProjects = filteredProjects.Distinct().ToList();
            }
            else if (_criteria.ProjectIds.IsNullOrEmpty())
            {
                // Show all project data
                filteredProjects.AddRange(projects.Select(p => p.Id));
            }

            // Filter by Selected Project Ids
            projects = projects.Where(p => filteredProjects.Contains(p.Id));

            var taskIds = projects.SelectMany(p => p.Tasks.Select(t => t.Id))
                .Distinct();

            var tasks = context.ProjectTasks.AsNoTracking()
                .Include(pt => pt.TimesheetEntries)
                    .ThenInclude(entry => entry.TimesheetDaily)
                        .ThenInclude(daily => daily.Timesheet)
                .Where(pt => taskIds.Contains(pt.Id))
                .Select(pt => new ProjectTask
                {
                    TimesheetEntries = pt.TimesheetEntries,
                }).ToList();

            var userIds = tasks
                .SelectMany(t => t.TimesheetEntries)
                .Where(entry => dateRanges.IsNullOrEmpty() || dateRanges.Any(date => date.StartDate.Value <= entry.TimesheetDaily.DateEntry.ToDateOnly() &&
                            entry.TimesheetDaily.DateEntry.ToDateOnly() <= date.EndDate.Value))
                .Select(e => e.TimesheetDaily.Timesheet.UserId)
                .Distinct();

            var query = context.Users.AsNoTracking()
                .Where(u => userIds.Contains(u.Id) && u.IsActive).ToList();

            return query
                .OrderBy(user => user.FirstName).ThenBy(user => user.LastName)
                .Select(user => new ProjectUtilisationQueryResult
            {
                UserId = user.Id,
                UserName = $"{user.FirstName.ToPascalCase()} {user.LastName.ToPascalCase()}",
                TimesheetEntries = tasks
                    .Where(task => task.TimesheetEntries.Any(entry => entry.TimesheetDaily.Timesheet.UserId == user.Id))
                    .SelectMany(task => task.TimesheetEntries
                        .Where(entry => entry.TimesheetDaily.Timesheet.UserId == user.Id)
                        .Where(entry => dateRanges.IsNullOrEmpty() || dateRanges.Any(date => date.StartDate.Value <= entry.TimesheetDaily.DateEntry.ToDateOnly() &&
                            entry.TimesheetDaily.DateEntry.ToDateOnly() <= date.EndDate.Value))
                        .Select(entry => new TimesheetEntryDto
                        {
                            Id = entry.Id,
                            BillingType = entry.BillingType,
                            TimeIn = entry.TimeIn,
                            TimeOut = entry.TimeOut,
                        })).ToList()
            }).AsQueryable();
        }
    }

    public class ProjectUtilisationQueryFilter : BaseFilterCriteria
    {
       public List<Guid> ProjectIds { get; set; }
       public List<MonthlyType> TargetMonths { get; set; }
       public bool? ShowFavoriteProjectsData { get; set; }
    }

    public class ProjectUtilisationQueryResult
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public IEnumerable<TimesheetEntryDto> TimesheetEntries { get; set; }
    }
}