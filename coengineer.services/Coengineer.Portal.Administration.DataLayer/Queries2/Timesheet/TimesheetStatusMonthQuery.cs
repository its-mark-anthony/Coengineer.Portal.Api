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
        {
            this
                .SkipPagination()
                .SkipCount();
        }

        protected override IQueryable<TimesheetStatusDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var userApprovalPaths = context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .ConditionalWhere(() => !_criteria.ShowAllUsers,
                    entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == UserContext.UserId))
                .AsEnumerable();

            var usersAssigned = context.Users
                .AsNoTracking()
                .Include(entity => entity.EntityModuleApprovalPaths)
                .Where(entity => entity.IsActive && entity.EntityModuleApprovalPaths
                    .Any(path => path.TargetEntityType == EntityType.Timesheet &&
                        path.EntityType == EntityType.User &&
                        (userApprovalPaths.Any(approvalPath => approvalPath.Id == path.ApprovalPathId) ||
                        path.EntityId == UserContext.UserId)))
                .AsEnumerable()
                .OrderBy(entity => entity.GenerateDisplayName())
                .ToList();

            // Filter by Name
            if (!string.IsNullOrWhiteSpace(_criteria.UserName))
                usersAssigned = usersAssigned
                    .Where(user => user.GenerateDisplayName().Contains(_criteria.UserName, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();

            // Apply manual Pagination to lessen data
            SetTotalCount(usersAssigned.Count());

            usersAssigned = usersAssigned
                .AsQueryable()
                .ApplyPaging(_criteria.Paging)
                .ToList();

            var userIds = usersAssigned.Select(user => user.Id);

            // get only necessary timesheet of user's
            var query = context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.ApprovalHistories)
                    .ThenInclude(history => history.Approver)
                        .ThenInclude(approver => approver.User)
                .Where(timesheet => _criteria.Date.GetCurrentStartDate() <= timesheet.DateFrom &&
                                    _criteria.Date.GetOffsetStartDate(0, 1) >= timesheet.DateTo &&
                                    userIds.Contains(timesheet.UserId))
                // Filter by Tenant
                .Where(timesheet => timesheet.TenantId == UserContext.TenantId)
                .AsEnumerable();

            // Filter by Status
            if (!_criteria.Statuses.IsNullOrEmpty())
                query = query.Where(timesheet => _criteria.Statuses.Contains(timesheet.Status));

            var weekRangeList = NodatimeUtility.GetWeeksInMonthByDate(_criteria.Date);
            var summary = usersAssigned.Select(user =>
            {
                var timesheet = query.Where(entity => entity.UserId == user.Id && entity.Status != ApprovalStatus.Cancelled);

                return new TimesheetStatusDto()
                {
                    UserId = user.Id,
                    UserName = user.GenerateDisplayName(),
                    MonthYear = _criteria.Date.GetMonthYearFormat(),
                    TimesheetWeeklyStatus = timesheet?.Select(source => new TimesheetWeeklyStatusDto()
                    {
                        WeekNo = weekRangeList.FindIndex(week => week.StartDate <= source.DateFrom.GetOffset(0,0,1) && source.DateFrom.GetOffset(0, 0, 1) <= week.EndDate) + 1,
                        DateFrom = weekRangeList.FirstOrDefault(week => week.StartDate <= source.DateFrom.GetOffset(0, 0, 1) && source.DateFrom.GetOffset(0, 0, 1) <= week.EndDate).StartDate.Value,
                        DateTo = weekRangeList.FirstOrDefault(week => week.StartDate <= source.DateFrom.GetOffset(0, 0, 1) && source.DateFrom.GetOffset(0, 0, 1) <= week.EndDate).EndDate.Value,
                        BillableHours = source.TimesheetDailies.Sum(daily =>
                                            daily.TimesheetEntries.Where(entry =>
                                                entry.BillingType == BillingType.Billable).Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))).RoundOff(2),
                        NonBillableHours = source.TimesheetDailies.Sum(daily =>
                                            daily.TimesheetEntries.Where(entry =>
                                                entry.BillingType == BillingType.NonBillable).Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))).RoundOff(2),
                        ApprovalStatus = source.Status,
                        SubStatus = source.LatestHistory?.LatestStatus?.SubStatus,
                        ApprovalProcessor = new ApprovalProcessorDto()
                        {
                            PreviousApprover = source.LatestHistory?.Approver?.GenerateDisplayName(),
                            PreviousApproverId = source.LatestHistory?.Approver?.Id,
                            NextApprover = source.LatestHistory?.NextApprover,
                            NextApproverId = source.LatestHistory?.NextApproverId,
                        },
                        Id = source.Id
                    })
                    .OrderBy(timesheet => timesheet.DateFrom).ToArray()
                };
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
