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
                .Include(timesheet => timesheet.ApprovalHistories)
                    .ThenInclude(history => history.Approver)
                        .ThenInclude(approver => approver.User)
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
                .Include(entity => entity.Module)
                .Where(entity => entity.Module.Code == EntityType.Timesheet &&
                    userApprovalPaths.Any(approvalPath => approvalPath.Id == entity.ApprovalPathId) &&
                    entity.User.IsActive)
                .Select(entity => entity.User)
                .ToList();

            var currentUserApprovalPaths = userApprovalPaths
                .ToList()
                .Where(paths => paths.ApprovalPathItems.Any(items => items.Approver.UserId == UserContext.UserId))
                .AsEnumerable();

            var currentUserApprover = currentUserApprovalPaths.FirstOrDefault()?
                .ApprovalPathItems.Where(item => item.Approver.UserId == UserContext.UserId)
                .FirstOrDefault()?.Approver;

            var usersUnderOwnApprovalPath = currentUserApprovalPaths != null ? context.UserModuleApprovalPaths
                .Include(entity => entity.User)
                .Include(entity => entity.Module)
                .Include(entity => entity.ApprovalPath)
                .Where(entity => entity.Module.Code == EntityType.Timesheet &&
                    entity.User.IsActive)
                .ToList()
                .Where(entity => currentUserApprovalPaths.Any(paths => paths.Id == entity.ApprovalPathId))
                .Select(entity => entity.User).ToList() : new List<User>();

            // Filter by Name
            if (!string.IsNullOrWhiteSpace(_criteria.UserName))
                usersAssigned = usersAssigned
                    .Where(user => user.GenerateDisplayName().Contains(_criteria.UserName))
                    .ToList();

            // Filter by Status
            if (!_criteria.Statuses.IsNullOrEmpty())
                query = query.Where(timesheet => _criteria.Statuses.Contains(timesheet.Status));

            var weekRangeList = NodatimeUtility.GetWeeksInMonthByDate(_criteria.Date);

            var summary = usersAssigned.Select(user =>
            {
                var timesheet = query.Where(entity => entity.UserId == user.Id);

                return new TimesheetStatusDto()
                {
                    UserId = user.Id,
                    UserName = user.GenerateDisplayName(),
                    MonthYear = _criteria.Date.GetMonthYearFormat(),
                    TimesheetWeeklyStatus = timesheet?.Select(source => new TimesheetWeeklyStatusDto()
                    {
                        WeekNo = weekRangeList.FindIndex(week => week.StartDate == source.DateFrom && week.EndDate == source.DateTo) + 1,
                        DateFrom = source.DateFrom,
                        DateTo = source.DateTo,
                        ApprovalStatus = source.Status,
                        ApprovalProcessor = new ApprovalProcessorDto()
                        {
                            PreviousApprover = source.LatestHistory?.Approver?.GenerateDisplayName(),
                            PreviousApproverId = source.LatestHistory?.Approver?.Id,
                            NextApprover = source.LatestHistory?.NextApprover,
                            NextApproverId = source.LatestHistory?.NextApproverId,
                            IsPendingOnOthers = source.LatestHistory?.NextApproverId != null ?
                                currentUserApprover != null && currentUserApprover.Id != source.LatestHistory?.NextApproverId :
                                source.Status == ApprovalStatus.WaitingForApproval && currentUserApprover != null &&
                                currentUserApprover.Id != source.LatestHistory?.Approver?.Id,
                            IsUnderMyApproval = usersUnderOwnApprovalPath.Exists(path => path.Id.Equals(user.Id))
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
