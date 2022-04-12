using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimesheetSummaryQuery :
        IDbQuery2<TimesheetSummaryDto, TimesheetSummaryCriteria>
    { }

    public class TimesheetSummaryQuery :
        DbQueryBase2<TimesheetSummaryDto, TimesheetSummaryCriteria>,
        ITimesheetSummaryQuery
    {
        public TimesheetSummaryQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<TimesheetSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Timesheets
                .Include(budget => budget.ApprovalHistories)
                .ConditionalWhere(() => _criteria.StartDate.HasValue,
                    timesheet => _criteria.StartDate.Value <= timesheet.DateFrom)
                .ConditionalWhere(() => _criteria.EndDate.HasValue,
                    timesheet => _criteria.EndDate.Value >= timesheet.DateTo);

            var userApprovalPaths = context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .ConditionalWhere(() => !_criteria.ShowAllUsers,
                    entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == UserContext.UserId))
                .AsEnumerable();

            var usersAssigned = context.UserModuleApprovalPaths
                .Include(entity => entity.User)
                .Where(entity => entity.Module.Code == EntityType.Timesheet &&
                    userApprovalPaths.Any(approvalPath => approvalPath.Id == entity.ApprovalPathId) &&
                    entity.User.IsActive)
                .Select(entity => entity.User)
                .ToList();

            var summary = query
                .AsEnumerable()
                .GroupBy(entity => entity.UserId)
                .Where(group => usersAssigned.Any(user => user.Id.Equals(group.Key)))
                .Select(group => new TimesheetSummaryDto()
                {
                    UserId = group.Key,
                    UserName = usersAssigned.Find(user => user.Id.Equals(group.Key))?.GenerateDisplayName(),
                    TimesheetWeekly = group.Select(source => new TimesheetWeekSummaryDto()
                    {
                        DateFrom = source.DateFrom,
                        DateTo = source.DateTo,
                        Status = source.Status,
                    }).OrderBy(timesheet => timesheet.DateFrom).ToArray()
                });

            return summary.AsQueryable();
        }
    }

    public class TimesheetSummaryCriteria : BaseCriteria
    {
        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public bool ShowAllUsers { get; set; }
    }
}
