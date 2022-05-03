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
    public interface ITimesheetDetailsQuery :
        IDbQuery2<TimesheetDto, TimesheetListCriteria>
    { }

    public class TimesheetDetailsQuery :
        DbQueryBase2<TimesheetDto, TimesheetListCriteria>,
        ITimesheetDetailsQuery
    {
        public TimesheetDetailsQuery(AdministrationDbContext dbContext)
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
                        .Any(timesheetEntry => _criteria.TaskIds.Contains(timesheetEntry.TaskId))
                    ))
                .AsEnumerable();

            var timeOffRanges = context.TimeoffRanges
                .Include(range => range.Timeoffs)
                .Where(range => query.Any(timesheet => timesheet.UserId == range.UserId))
                .ToList();

            var currentUserApprover = context.Approvers
                .FirstOrDefault(entity => entity.UserId.Equals(UserContext.UserId));

            var currentUserApprovalPath = context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .Where(entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == UserContext.UserId))
                .AsEnumerable()
                .FirstOrDefault();

            var usersUnderOwnApprovalPath = currentUserApprovalPath != null ?
                context.UserModuleApprovalPaths
                    .Include(entity => entity.User)
                    .Include(entity => entity.Module)
                    .Include(entity => entity.ApprovalPath)
                    .Where(entity => entity.Module.Code == EntityType.Timesheet &&
                        currentUserApprovalPath.Id == entity.ApprovalPathId &&
                        entity.User.IsActive)
                    .Select(entity => entity.User)
                    .ToList() : new List<User>();

            var approvalPaths = context.UserModuleApprovalPaths
                .Include(entity => entity.Module)
                .Where(entity => entity.Module.Code == EntityType.Timesheet)
                .ToList();

            var timesheets = query
                .Select(timesheet => new TimesheetDto()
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
                    .OrderBy(daily => daily.DateEntry)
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
                        IsUnderMyApproval = usersUnderOwnApprovalPath.Exists(path => path.Id.Equals(timesheet.UserId))
                    },
                    ApprovalStatus = timesheet.Status,
                    HasApprovalPath = approvalPaths.Any(path => path.UserId.Equals(timesheet.UserId)),
                    Timeoffs = GetTimeoffs(timeOffRanges, timesheet),
                    TimeoffHours = GetTimeoffHours(timeOffRanges, timesheet),
                }).ToList();

            return timesheets
                .OrderBy(entity => entity.DateTo)
                .AsQueryable();
        }

        private List<TimeoffDto> GetTimeoffs(List<TimeoffRange> timeOffRanges, Timesheet timesheet)
        {
            var timeOffRange = timeOffRanges
                        .Where(range => range.StartDate >= timesheet.DateFrom &&
                               range.EndDate <= timesheet.DateTo &&
                               range.UserId == timesheet.UserId);
            return timeOffRange?
                .Select(range => new TimeoffRangeDto()
                {
                    Id = range.Id,
                    Timeoffs = range.Timeoffs.Select(timeoff => new TimeoffDto()
                    {
                        Id = timeoff.Id,
                        Type = timeoff.Type,
                        Range = timeoff.Range,
                        DateEntry = timeoff.DateEntry,
                        Comment = timeoff.Comment,
                        DurationInHours = timeoff.DurationInHours,
                        CreatedOn = timeoff.CreatedOn,
                        CreatorId = timeoff.CreatorId,
                        CreatedBy = timeoff.CreatedBy,
                        UpdatedOn = timeoff.UpdatedOn,
                        UpdaterId = timeoff.UpdaterId,
                        UpdatedBy = timeoff.UpdatedBy,
                    }).ToArray()
                })
                .SelectMany(range => range.Timeoffs)
                .ToList() ?? new List<TimeoffDto>();
        }

        private decimal GetTimeoffHours(List<TimeoffRange> timeOffRanges, Timesheet timesheet)
        {
            var timeOffRange = timeOffRanges
                        .Where(range => range.StartDate >= timesheet.DateFrom &&
                               range.EndDate <= timesheet.DateTo &&
                               range.UserId == timesheet.UserId);
            return timeOffRange?
                .Select(range => new TimeoffRangeDto()
                {
                    Id = range.Id,
                    Timeoffs = range.Timeoffs.Select(timeoff => new TimeoffDto()
                    {
                        Id = timeoff.Id,
                        Type = timeoff.Type,
                        Range = timeoff.Range,
                        DateEntry = timeoff.DateEntry,
                        Comment = timeoff.Comment,
                        DurationInHours = timeoff.DurationInHours,
                        CreatedOn = timeoff.CreatedOn,
                        CreatorId = timeoff.CreatorId,
                        CreatedBy = timeoff.CreatedBy,
                        UpdatedOn = timeoff.UpdatedOn,
                        UpdaterId = timeoff.UpdaterId,
                        UpdatedBy = timeoff.UpdatedBy,
                    }).ToArray()
                })
                .SelectMany(range => range.Timeoffs)
                .Sum(timeoff => timeoff.DurationInHours) ?? 0M;
        }
    }

    public class TimesheetListCriteria : BaseFilterCriteria
    {
        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Guid? UserId { get; set; }

        public Instant? WeekStartEntry { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }
    }
}
