using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimesheetListQuery :
        IDbQuery2<TimesheetDto, TimesheetListCriteria>
    { }

    public class TimesheetListQuery :
        DbQueryBase2<TimesheetDto, TimesheetListCriteria>,
        ITimesheetListQuery
    {
        public TimesheetListQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<TimesheetDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Timesheets.AsNoTracking()
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.ApprovalHistories)
                    .ThenInclude(history => history.Approver)
                        .ThenInclude(approver => approver.User)
                .Include(timesheet => timesheet.TimeoffRanges)
                    .ThenInclude(range => range.Timeoffs
                        .Where(timeoff => timeoff.Type != TimeoffType.TimeOffInLieu))
                .Include(timesheet => timesheet.TimeoffRanges)
                    .ThenInclude(range => range.ApprovalHistories
                            .OrderByDescending(history => history.CreatedOn))
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    timesheet => timesheet.Id == _criteria.Id)
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    timesheet => _criteria.Ids.Contains(timesheet.Id))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == _criteria.UserId)
                .ConditionalWhere(() => !_criteria.UserIds.IsNullOrEmpty(),
                    timesheet => _criteria.UserIds.Contains(timesheet.UserId))
                .ConditionalWhere(() => _criteria.WeekStartEntry.HasValue,
                    timesheet => _criteria.WeekStartEntry.Value >= timesheet.DateFrom
                        && _criteria.WeekStartEntry.Value <= timesheet.DateTo)
                .ConditionalWhere(() => _criteria.DateFrom.HasValue && _criteria.DateTo.HasValue,
                    timesheet => timesheet.TimesheetDailies
                        .Any(daily => daily.DateEntry >= _criteria.DateFrom.Value
                            && daily.DateEntry <= _criteria.DateTo.Value))
                .ConditionalWhere(() => !_criteria.TaskIds.IsNullOrEmpty(),
                    timesheet => timesheet.TimesheetDailies
                    .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                        .Any(timesheetEntry => timesheetEntry.TaskId.HasValue && _criteria.TaskIds.Contains(timesheetEntry.TaskId.Value))
                    ))
                .ConditionalWhere(() =>
                    !_criteria.Statuses.IsNullOrEmpty(),
                    timesheet => timesheet.ApprovalHistories
                        .Where(history =>
                            history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1)
                        .Any(history => _criteria.Statuses.Contains(history.EntityStatus)))
                .AsSplitQuery();

            var currentUserApprover = context.Approvers.AsNoTracking()
                .Where(entity => entity.UserId.Equals(UserContext.UserId))
                .Select(entity => entity.Id);

            var currentUserApprovalPath = context.ApprovalPaths.AsNoTracking()
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .Where(entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == UserContext.UserId))
                .Select(entity => entity.Id);

            var usersUnderOwnApprovalPath = context.Users.AsNoTracking()
                .Include(entity => entity.EntityModuleApprovalPaths)
                .Where(entity => entity.EntityModuleApprovalPaths
                    .Any(entityPath => entityPath.TargetEntityType == EntityType.Timesheet &&
                        entityPath.EntityType == EntityType.User &&
                        currentUserApprovalPath.Any(pathId => pathId == entityPath.ApprovalPathId)) &&
                        entity.IsActive)
                .Select(entity => entity.Id);

            var approvalPaths = context.EntityModuleApprovalPaths.AsNoTracking()
                .Where(entity => entity.TargetEntityType == EntityType.Timesheet &&
                    entity.EntityType == EntityType.User)
                .Select(entity => entity.EntityId);

            return query
                .OrderByDescending(entity => entity.DateTo)
                .Select(timesheet => new TimesheetDto
                {
                    Id = timesheet.Id,
                    UserId = timesheet.UserId,
                    DateFrom = timesheet.DateFrom,
                    DateTo = timesheet.DateTo,
                    CreatedOn = timesheet.CreatedOn,
                    CreatorId = timesheet.CreatorId,
                    CreatedBy = timesheet.CreatedBy,
                    TimesheetDailies = timesheet.TimesheetDailies.OrderByDescending(daily => daily.DateEntry).Select(daily => new TimesheetDailyDto()
                    {
                        Id = daily.Id,
                        DateEntry = daily.DateEntry,
                        TimesheetEntries = daily.TimesheetEntries.OrderBy(entry => entry.TimeIn).Select(entry => new TimesheetEntryDto()
                        {
                            Id = entry.Id,
                            TimeIn = entry.TimeIn,
                            TimeOut = entry.TimeOut,
                            BillingType = entry.BillingType,
                            TaskId = entry.TaskId,
                            Comment = entry.Comment,
                            CreatedOn = entry.CreatedOn,
                            CreatorId = entry.CreatorId,
                            CreatedBy = entry.CreatedBy,
                        })
                    }),
                    ApprovalProcessor = new ApprovalProcessorDto()
                    {
                        PreviousApprover = timesheet.ApprovalHistories
                            .Where(history => history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                            .OrderByDescending(history => history.CreatedOn)
                            .Take(1)
                            .Where(history => history.ApproverId != null)
                            .Select(history => $"{history.Approver.User.FirstName} {history.Approver.User.LastName}").FirstOrDefault(),
                        PreviousApproverId = timesheet.ApprovalHistories
                            .Where(history => history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                            .OrderByDescending(history => history.CreatedOn)
                            .Take(1).FirstOrDefault().ApproverId,
                        NextApprover = timesheet.ApprovalHistories
                            .Where(history => history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                            .OrderByDescending(history => history.CreatedOn)
                            .Take(1).FirstOrDefault().NextApprover,
                        NextApproverId = timesheet.ApprovalHistories
                            .Where(history => history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                            .OrderByDescending(history => history.CreatedOn)
                            .Take(1).FirstOrDefault().NextApproverId,
                        IsPendingOnOthers = timesheet.ApprovalHistories
                            .Where(history => history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                            .OrderByDescending(history => history.CreatedOn)
                            .Take(1).Any(history => (history.NextApproverId.HasValue || history.EntityStatus == ApprovalStatus.WaitingForApproval)
                                && currentUserApprover.Any(userApprover => userApprover != history.NextApproverId)),
                        IsUnderMyApproval = _criteria.CanEditOthers ? true : usersUnderOwnApprovalPath.Any(pathId => pathId.Equals(timesheet.UserId)),
                        IsUserView = timesheet.UserId == UserContext.UserId
                    },
                    ApprovalStatus = timesheet.ApprovalHistories
                        .Where(history => history.BatchNumber == timesheet.ApprovalHistories.Max(approval => approval.BatchNumber))
                        .OrderByDescending(history => history.CreatedOn)
                        .Take(1).FirstOrDefault().EntityStatus,
                    HasApprovalPath = approvalPaths.Any(pathId => pathId.Equals(timesheet.UserId)),
                    TimeoffRangeDto = timesheet.TimeoffRanges
                        .Where(range => range.ApprovalHistories
                            .Where(history => history.BatchNumber == range.ApprovalHistories.Max(approval => approval.BatchNumber))
                            .OrderByDescending(history => history.CreatedOn)
                            .Take(1)
                            .Any(history => history.EntityStatus != ApprovalStatus.Cancelled &&
                                 history.EntityStatus != ApprovalStatus.Rejected))
                        .Where(range => range.Timeoffs.Any(timeoff => timeoff.DateEntry >= timesheet.DateFrom &&
                                       timeoff.DateEntry <= timesheet.DateTo &&
                                       timeoff.Type != TimeoffType.TimeOffInLieu))
                        .Select(ranges => new TimeoffRangeDto
                        {
                            Id = ranges.Id,
                            UserId = ranges.UserId,
                            Timeoffs = ranges.Timeoffs
                            .Where(timeoff => timeoff.DateEntry >= timesheet.DateFrom &&
                                       timeoff.DateEntry <= timesheet.DateTo &&
                                       timeoff.Type != TimeoffType.TimeOffInLieu)
                            .Select(timeoff => new TimeoffDto
                            {
                                Id = timeoff.Id,
                                TimeoffRangeId = timeoff.TimeoffRangeId,
                                Range = timeoff.Range,
                                Comment = timeoff.Comment,
                                DateEntry = timeoff.DateEntry,
                                Type = timeoff.Type,
                                DurationInHours = timeoff.DurationInHours,
                            })
                        })
                });
        }

    }

    public class TimesheetListCriteria : BaseFilterCriteria
    {
        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public Guid? UserId { get; set; }

        public Instant? WeekStartEntry { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public bool CanEditOthers { get; set; } 
    }
}
