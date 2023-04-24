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
            var query = context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.ApprovalHistories)
                    .ThenInclude(history => history.Approver)
                        .ThenInclude(approver => approver.User)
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
                .AsEnumerable();

            var timeOffs = context.Timeoffs
                .Include(timeoff => timeoff.TimeoffRange)
                    .ThenInclude(timeoff => timeoff.ApprovalHistories)
                .Where(timeoff => query.Any(timesheet => timesheet.UserId == timeoff.TimeoffRange.UserId))
                .Where(timeoff => timeoff.TimeoffRange.ApprovalHistories
                    .Where(history => history.BatchNumber == timeoff.TimeoffRange.ApprovalHistories.Max(approval => approval.BatchNumber))
                    .OrderByDescending(history => history.CreatedOn)
                    .Take(1)
                    .Any(history => history.EntityStatus != ApprovalStatus.Cancelled &&
                         history.EntityStatus != ApprovalStatus.Rejected))
                .ToList();

            var currentUserApprover = context.Approvers
                .FirstOrDefault(entity => entity.UserId.Equals(UserContext.UserId));

            var currentUserApprovalPath = context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .Where(entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == UserContext.UserId))
                .AsEnumerable();

            var usersUnderOwnApprovalPath = currentUserApprovalPath != null ? context.Users
                .Include(entity => entity.EntityModuleApprovalPaths)
                .Where(entity => entity.EntityModuleApprovalPaths
                    .Any(entityPath => entityPath.TargetEntityType == EntityType.Timesheet &&
                        entityPath.EntityType == EntityType.User &&
                        currentUserApprovalPath.Any(path => path.Id == entityPath.ApprovalPathId)) &&
                        entity.IsActive)
                .ToList() : new List<User>();

            var approvalPaths = context.EntityModuleApprovalPaths
                .Where(entity => entity.TargetEntityType == EntityType.Timesheet &&
                    entity.EntityType == EntityType.User)
                .ToList();

            var timesheets = query
                .Select(timesheet =>
                {
                    var timeoffList = GetTimeoffs(timeOffs, timesheet);
                    return new TimesheetDto()
                    {
                        Id = timesheet.Id,
                        UserId = timesheet.UserId,
                        DateFrom = timesheet.DateFrom,
                        DateTo = timesheet.DateTo,
                        BillableHours = timesheet.TimesheetDailies.Sum(daily =>
                                    daily.TimesheetEntries.Where(entry =>
                                        entry.BillingType == BillingType.Billable).Sum(entry => entry.Hours)),
                        NonBillableHours = timesheet.TimesheetDailies.Sum(daily =>
                                    daily.TimesheetEntries.Where(entry =>
                                        entry.BillingType == BillingType.NonBillable).Sum(entry => entry.Hours)),
                        CreatedOn = timesheet.CreatedOn,
                        CreatorId = timesheet.CreatorId,
                        CreatedBy = timesheet.CreatedBy,
                        TimesheetDailies = timesheet.TimesheetDailies.Select(daily => new TimesheetDailyDto()
                        {
                            Id = daily.Id,
                            DateEntry = daily.DateEntry,
                            TimesheetEntries = daily.TimesheetEntries.Select(entry => new TimesheetEntryDto()
                            {
                                Id = entry.Id,
                                TimeIn = entry.TimeIn,
                                TimeOut = entry.TimeOut,
                                BillingType = entry.BillingType,
                                TaskId = entry.TaskId,
                                Comment = entry.Comment,
                                Hours = entry.Hours,
                                CreatedOn = entry.CreatedOn,
                                CreatorId = entry.CreatorId,
                                CreatedBy = entry.CreatedBy,
                            })
                            .OrderBy(entry => entry.TimeIn)
                            .ToArray(),
                        })
                        .OrderByDescending(daily => daily.DateEntry)
                        .ToArray(),
                        ApprovalProcessor = new ApprovalProcessorDto()
                        {
                            PreviousApprover = timesheet.LatestHistory?.Approver?.GenerateDisplayName(),
                            PreviousApproverId = timesheet.LatestHistory?.Approver?.Id,
                            NextApprover = timesheet.LatestHistory?.NextApprover,
                            NextApproverId = timesheet.LatestHistory?.NextApproverId,
                            IsPendingOnOthers = timesheet.LatestHistory?.NextApproverId != null ?
                                    currentUserApprover != null && currentUserApprover.Id != timesheet.LatestHistory?.NextApproverId :
                                    timesheet.Status == ApprovalStatus.WaitingForApproval && currentUserApprover != null &&
                                    currentUserApprover.Id != timesheet.LatestHistory?.Approver?.Id,
                            IsUnderMyApproval = _criteria.CanEditOthers ?
                                true : usersUnderOwnApprovalPath.Exists(path => path.Id.Equals(timesheet.UserId)),
                            IsUserView = timesheet.UserId == UserContext.UserId
                        },
                        ApprovalStatus = timesheet.Status,
                        HasApprovalPath = approvalPaths.Any(path => path.EntityId.Equals(timesheet.UserId)),
                        Timeoffs = timeoffList,
                        TimeoffHours = timeoffList.Sum(timeoff => timeoff.DurationInHours),
                    };
                });

            // Filter by Statuses
            if (!_criteria.Statuses.IsNullOrEmpty())
                timesheets = timesheets.Where(entity => _criteria.Statuses.Contains(entity.ApprovalStatus));

            return timesheets
                .OrderByDescending(entity => entity.DateTo)
                .AsQueryable();
        }

        private static List<TimeoffDto> GetTimeoffs(List<Timeoff> timeOffs, Timesheet timesheet)
        {
            var timeoffList = timeOffs
                        .Where(timeoff => timeoff.DateEntry >= timesheet.DateFrom &&
                               timeoff.DateEntry <= timesheet.DateTo &&
                               timeoff.TimeoffRange.UserId == timesheet.UserId &&
                               timeoff.Type != TimeoffType.TimeOffInLieu);
            return timeoffList?
                .Select(timeoff => new TimeoffDto()
                {
                    Id = timeoff.Id,
                    UserId = timeoff.TimeoffRange.UserId,
                    Type = timeoff.Type,
                    Range = timeoff.Range,
                    DateEntry = timeoff.DateEntry,
                    Comment = timeoff.Comment,
                    DurationInHours = timeoff.DurationInHours,
                })
                .ToList() ?? new List<TimeoffDto>();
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
