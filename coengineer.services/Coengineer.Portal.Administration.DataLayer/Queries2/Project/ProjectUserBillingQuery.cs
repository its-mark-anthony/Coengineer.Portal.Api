using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectUserBillingQuery :
        IDbQuery2<ProjectUserBillingResult, ProjectUserBillingCriteria>
    { }

    public class ProjectUserBillingQuery :
        DbQueryBase2<ProjectUserBillingResult, ProjectUserBillingCriteria>,
        IProjectUserBillingQuery
    {

        public ProjectUserBillingQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectUserBillingResult> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Users.AsNoTracking()
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    user => user.Id.Equals(_criteria.UserId.Value))
                .ConditionalWhere(() => !_criteria.UserIds.IsNullOrEmpty(),
                    user => _criteria.UserIds.Contains(user.Id));

            var projects = context.Projects.AsNoTracking()
                .Include(project => project.Tasks)
                .Where(project => project.Id == _criteria.ProjectId);

            var taskIds = projects.SelectMany(project => project.Tasks.Select(task => task.Id))
                .Distinct();

            var tasks = context.ProjectTasks.AsNoTracking()
                .Include(task => task.TimesheetEntries)
                    .ThenInclude(entry => entry.TimesheetDaily)
                        .ThenInclude(daily => daily.Timesheet)
                .Where(task => task.ProjectId == _criteria.ProjectId)
                .Where(task => taskIds.Contains(task.Id));

            return query.Select(user => new ProjectUserBillingResult
            {
                UserId = user.Id,
                UserName = $"{user.FirstName} {user.LastName}",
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

    public class ProjectUserBillingCriteria : BaseFilterCriteria
    {
        public Guid ProjectId { get; set; }

        public Guid? UserId { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }
    }

    public class ProjectUserBillingResult
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public IEnumerable<TimesheetEntryDto> TimesheetEntries { get; set; }
    }
}
