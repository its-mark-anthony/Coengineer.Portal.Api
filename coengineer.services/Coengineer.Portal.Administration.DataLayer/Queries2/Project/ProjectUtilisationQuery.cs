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

            var projects = context.Projects.AsNoTracking()
                .Include(p => p.Tasks)
                .Where(p => p.TenantId == UserContext.TenantId && p.CompanyId == UserContext.CompanyId)
                .ConditionalWhere(() => !_criteria.ProjectIds.IsNullOrEmpty(),
                    p => _criteria.ProjectIds.Contains(p.Id));

            var taskIds = projects.SelectMany(p => p.Tasks.Select(t => t.Id))
                .Distinct();

            var tasks = context.ProjectTasks.AsNoTracking()
                .Include(t => t.TimesheetEntries)
                    .ThenInclude(e => e.TimesheetDaily)
                        .ThenInclude(d => d.Timesheet)
                .Where(t => taskIds.Contains(t.Id));

            var userIds = tasks.SelectMany(t => t.TimesheetEntries.Select(e => e.TimesheetDaily.Timesheet.UserId))
                .Distinct();

            var query = context.Users.AsNoTracking()
                .Where(u => userIds.Contains(u.Id) && u.IsActive);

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
                        .Select(entry => new TimesheetEntryDto
                        {
                            Id = entry.Id,
                            BillingType = entry.BillingType,
                            TimeIn = entry.TimeIn,
                            TimeOut = entry.TimeOut,
                        })).ToList()
            });
        }
    }

    public class ProjectUtilisationQueryFilter : BaseFilterCriteria
    {
       public List<Guid> ProjectIds { get; set; }
       public DateOnly? StartDate { get; set; }
       public DateOnly? EndDate { get; set; }
    }

    public class ProjectUtilisationQueryResult
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public IEnumerable<TimesheetEntryDto> TimesheetEntries { get; set; }
    }
}