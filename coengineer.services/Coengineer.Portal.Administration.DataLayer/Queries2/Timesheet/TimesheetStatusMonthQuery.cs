using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimesheetStatusMonthQuery :
        IDbQuery2<TimesheetStatusDto, TimesheetStatusMonthCriteria>
    { }

    public class TimesheetStatusMonthQuery :
        DbQueryBase2<TimesheetStatusDto, TimesheetStatusMonthCriteria>,
        ITimesheetStatusMonthQuery
    {
        public TimesheetStatusMonthQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<TimesheetStatusDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Timesheets
                .Include(budget => budget.ApprovalHistories)
                .Where(timesheet => _criteria.Date.GetCurrentStartDate() <= timesheet.DateFrom &&
                                    _criteria.Date.GetOffsetStartDate(0,1) >= timesheet.DateTo)
                .AsEnumerable();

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

            // Filter by Name
            if (!string.IsNullOrWhiteSpace(_criteria.UserName))
                usersAssigned = usersAssigned
                    .Where(user => user.GenerateDisplayName().Contains(_criteria.UserName))
                    .ToList();

            // Filter by Status
            if (!_criteria.Statuses.IsNullOrEmpty())
                query = query.Where(timesheet => _criteria.Statuses.Contains(timesheet.Status));

            var weekRangeList = NodatimeUtility.GetWeeksInMonthByDate(_criteria.Date);
            var summary = query
                .GroupBy(entity => entity.UserId)
                .Where(group => usersAssigned.Any(user => user.Id.Equals(group.Key)))
                .Select(group => new TimesheetStatusDto()
                {
                    UserId = group.Key,
                    UserName = usersAssigned.Find(user => user.Id.Equals(group.Key))?.GenerateDisplayName(),
                    MonthYear = _criteria.Date.GetMonthYearFormat(),
                    TimesheetWeeklyStatus = group.Select(source => new TimesheetWeeklyStatusDto()
                    {
                        DateFrom = source.DateFrom,
                        DateTo = source.DateTo,
                        Status = source.Status,
                        WeekNo = weekRangeList.FindIndex(week => week.StartDate == source.DateFrom && week.EndDate == source.DateTo) + 1,
                    }).OrderBy(timesheet => timesheet.DateFrom).ToArray()
                });

            return summary
                .OrderBy(entity => entity.UserName)
                .AsQueryable();
        }
    }

    public class TimesheetStatusMonthCriteria : BaseFilterCriteria
    {
        public Instant Date { get; set; }
        public string UserName { get; set; }
        public IEnumerable<ApprovalStatus> Statuses { get; set; }
        public bool ShowAllUsers { get; set; }
    }
}
