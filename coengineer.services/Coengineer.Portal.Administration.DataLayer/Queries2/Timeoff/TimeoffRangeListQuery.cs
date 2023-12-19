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
    public interface ITimeoffRangeListQuery :
        IDbQuery2<TimeoffRangeDto, TimeoffRangeListCriteria>
    { }

    public class TimeoffRangeListQuery :
        DbQueryBase2<TimeoffRangeDto, TimeoffRangeListCriteria>,
        ITimeoffRangeListQuery
    {
        public TimeoffRangeListQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<TimeoffRangeDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var userIds = new List<Guid>();
            if (!string.IsNullOrWhiteSpace(_criteria.UserName))
                userIds = GetUserIdAsync();

            var query = context.TimeoffRanges
                .Include(range => range.User)
                .Include(range => range.Timeoffs)
                .Include(range => range.ApprovalHistories)
                    .ThenInclude(history => history.Approver)
                        .ThenInclude(approver => approver.User)

                // Filter by Tenant
                .Where(range => range.TenantId == UserContext.TenantId)
                // Filter by Company
                .ConditionalWhere(() => !_criteria.ShowAllByTenant,
                    range => range.CompanyId == UserContext.CompanyId)

                .ConditionalWhere(() => _criteria.Id.HasValue,
                    range => range.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    range => range.UserId.Equals(_criteria.UserId.Value))
                .ConditionalWhere(() => _criteria.StartDate.HasValue && _criteria.EndDate.HasValue,
                    range => (range.StartDate >= _criteria.StartDate.Value && range.EndDate <= _criteria.EndDate.Value))
                .ConditionalWhere(() => !_criteria.Ranges.IsNullOrEmpty(),
                    range => range.Timeoffs.Any(timeoff => _criteria.Ranges.Contains(timeoff.Range)))
                .ConditionalWhere(() => !_criteria.Types.IsNullOrEmpty(),
                    range => range.Timeoffs.Any(timeoff => _criteria.Types.Contains(timeoff.Type)))
                .WherePropertyExists(_criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .WherePropertyExists(_criteria.UserIds,
                    (source => source.UserId, targetId => targetId))
                .WherePropertyExists(userIds,
                    (source => source.UserId, targetId => targetId))
                .AsEnumerable();

            var currentUserApprover = context.Approvers
                .FirstOrDefault(entity => entity.UserId.Equals(UserContext.UserId));

            var currentUserApprovalPath = context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .Where(entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == UserContext.UserId))
                .AsEnumerable();

            var userApprovalPaths = context.EntityModuleApprovalPaths.AsNoTracking()
                .Include(userPath => userPath.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(pathItem => pathItem.ApprovalPathItemStatuses)
                .Where(entity => entity.TargetEntityType == EntityType.User)
                .ToList();

            var usersUnderOwnApprovalPath = currentUserApprovalPath != null ? context.Users
                    .Include(entity => entity.EntityModuleApprovalPaths)
                    .Where(entity => entity.EntityModuleApprovalPaths
                        .Any(entityPath => entityPath.TargetEntityType == EntityType.Timeoff &&
                            entityPath.EntityType == EntityType.User && currentUserApprovalPath.Any(
                                path => path.Id == entityPath.ApprovalPathId)) &&
                        entity.IsActive)
                    .ToList() : new List<User>();

            var approvalPaths = context.EntityModuleApprovalPaths
                .Where(entity => entity.TargetEntityType == EntityType.Timeoff &&
                    entity.EntityType == EntityType.User)
                .ToList();

            var timeoffRanges = query
                .Select(range => new TimeoffRangeDto()
                {
                    Id = range.Id,
                    UserId = range.UserId,
                    UserDisplayName = range.User?.GenerateDisplayName(),
                    StartDate = range.StartDate,
                    EndDate = range.EndDate,
                    Reference = range.Reference,
                    IncludeWeekend = range.IncludeWeekend,
                    Timeoffs = range.Timeoffs.Select(timeoff => new TimeoffDto
                    {
                        Id = timeoff.Id,
                        UserId = range.UserId,
                        Type = timeoff.Type,
                        Range = timeoff.Range,
                        DateEntry = timeoff.DateEntry,
                        Comment = timeoff.Comment,
                        DurationInHours = timeoff.DurationInHours,
                    }),
                    ApprovalProcessor = new ApprovalProcessorDto()
                    {
                        PreviousApprover = range.LatestHistory?.Approver?.GenerateDisplayName(),
                        PreviousApproverId = range.LatestHistory?.Approver?.Id,
                        NextApprover = range.LatestHistory?.NextApprover,
                        NextApproverId = range.LatestHistory?.NextApproverId,
                        IsPendingOnOthers = range.LatestHistory?.NextApproverId != null ?
                                currentUserApprover != null && currentUserApprover.Id != range.LatestHistory?.NextApproverId :
                                range.ApprovalStatus == ApprovalStatus.WaitingForApproval && currentUserApprover != null &&
                                currentUserApprover.Id != range.LatestHistory?.Approver?.Id,
                        IsUnderMyApproval = usersUnderOwnApprovalPath.Exists(path => path.Id.Equals(range.UserId)),
                        IsUserView = range.UserId == UserContext.UserId
                    },
                    ApprovalStatus = range.ApprovalStatus,
                    SubStatus = range.LatestHistory?.LatestStatus?.SubStatus,
                    ApproverSubStatuses = userApprovalPaths.Where(userPath => userPath.EntityId == range.UserId)
                        .SelectMany(userPath => userPath.ApprovalPath.ApprovalPathItems)
                        .Where(pathItem => pathItem.ApproverId == range.LatestHistory?.NextApproverId)
                        .SelectMany(pathItem => pathItem.ApprovalPathItemStatuses)
                        .Select(pathItem => pathItem.SubStatus).Any() ?
                    userApprovalPaths.Where(userPath => userPath.EntityId == range.UserId)
                        .SelectMany(userPath => userPath.ApprovalPath.ApprovalPathItems)
                        .Where(pathItem => pathItem.ApproverId == range.LatestHistory?.NextApproverId)
                        .SelectMany(pathItem => pathItem.ApprovalPathItemStatuses)
                        .OrderBy(pathItem => pathItem.CreatedOn)
                        .Select(pathItem => new ApproverSubStatusesDto
                        {
                            Id = pathItem.Id,
                            SubStatus = pathItem.SubStatus,
                        }).ToList() : null,
                    HasApprovalPath = approvalPaths.Any(path => path.EntityId.Equals(range.UserId)),
                });

            // Filter by Statuses
            if (!_criteria.Statuses.IsNullOrEmpty())
                timeoffRanges = timeoffRanges.Where(entity => _criteria.Statuses.Contains(entity.ApprovalStatus));

            return timeoffRanges
                .OrderByDescending(entity => entity.StartDate)
                .AsQueryable();
        }

        private List<Guid> GetUserIdAsync()
        {
            try
            {
                var context = (DbContext as AdministrationDbContext);
                return context.Users
                        .ConditionalWhereContains(
                            (() => !string.IsNullOrWhiteSpace(_criteria.UserName),
                                _criteria.UserName, user => user.FirstName),
                            (() => !string.IsNullOrWhiteSpace(_criteria.UserName),
                                _criteria.UserName, user => user.LastName))
                        .Select(user => user.Id)
                        .ToList();
            }
            catch (Exception)
            {
                return new List<Guid>();
            }
        }
    }

    public class TimeoffRangeListCriteria : BaseFilterCriteria
    {
        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public IEnumerable<DayType> Ranges { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public IEnumerable<TimeoffType> Types { get; set; }

        public Guid? UserId { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public string UserName { get; set; }

        public bool ShowAllByTenant { get; set; }
    }
}
