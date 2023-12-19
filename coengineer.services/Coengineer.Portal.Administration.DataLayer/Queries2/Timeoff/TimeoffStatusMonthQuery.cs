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
    public interface ITimeoffStatusMonthQuery :
        IDbQuery2<TimeoffStatusDto, TimeoffStatusMonthCriteria>
    { }

    public class TimeoffStatusMonthQuery :
        DbQueryBase2<TimeoffStatusDto, TimeoffStatusMonthCriteria>,
        ITimeoffStatusMonthQuery
    {
        public TimeoffStatusMonthQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
            this
                .SkipPagination()
                .SkipCount();
        }

        protected override IQueryable<TimeoffStatusDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var userApprovalPaths = context.ApprovalPaths
                .AsNoTracking()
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
                    .Any(path => path.TargetEntityType == EntityType.Timeoff &&
                        path.EntityType == EntityType.User &&
                        (userApprovalPaths.Any(approvalPath => approvalPath.Id == path.ApprovalPathId) || path.EntityId == UserContext.UserId)))
                .AsEnumerable()
                .OrderBy(entity => entity.GenerateDisplayName())
                .ToList();

            // Filter by Name
            if (!string.IsNullOrWhiteSpace(_criteria.UserName))
                usersAssigned = usersAssigned
                    .Where(user => user.GenerateDisplayName().Contains(_criteria.UserName, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();

            // Apply manual Pagination to lessen data
            SetTotalCount(usersAssigned.Count);

            usersAssigned = usersAssigned
                .AsQueryable()
                .ApplyPaging(_criteria.Paging)
                .ToList();

            var userIds = usersAssigned.Select(user => user.Id);

            // get only necessary timeoff of user's
            var query = context.TimeoffRanges
                .AsNoTracking()
                .Include(timeoff => timeoff.Timeoffs)
                .Include(timeoff => timeoff.ApprovalHistories)
                    .ThenInclude(history => history.Approver)
                        .ThenInclude(approver => approver.User)
                .Where(timeoff => (_criteria.Date.GetCurrentStartDate() <= timeoff.StartDate &&
                                   _criteria.Date.GetOffsetStartDate(0, 1) > timeoff.StartDate) ||
                                  (_criteria.Date.GetCurrentStartDate() <= timeoff.EndDate &&
                                   _criteria.Date.GetOffsetStartDate(0, 1) > timeoff.EndDate) &&
                                    userIds.Contains(timeoff.UserId))
                // Filter by Tenant
                .Where(range => range.TenantId == UserContext.TenantId)
                .AsEnumerable();

            // Filter by Status
            if (!_criteria.Statuses.IsNullOrEmpty())
                query = query.Where(timeoff => _criteria.Statuses.Contains(timeoff.ApprovalStatus));

            var weekRangeList = NodatimeUtility.GetWeeksInMonthByDate(_criteria.Date);
            var summary = usersAssigned.Select(user =>
            {
                var timeoffRange = query.Where(entity => entity.UserId == user.Id);

                return new TimeoffStatusDto()
                {
                    UserId = user.Id,
                    UserName = user.GenerateDisplayName(),
                    MonthYear = _criteria.Date.GetDateStringByFormat("{0:MMM-yyyy}"),
                    TimeoffWeeklyStatus = timeoffRange?.Select(source => new TimeoffWeeklyStatusDto()
                    {
                        StartDate = source.StartDate,
                        EndDate = source.EndDate,
                        DurationInHours = source.Timeoffs?.Sum(timeoff => timeoff.DurationInHours) ?? 0M,
                        Type = source.Timeoffs.FirstOrDefault().Type,
                        Range = source.Timeoffs.FirstOrDefault().Range,
                        ApprovalStatus = source.ApprovalStatus,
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
                    .OrderBy(timeoffRange => timeoffRange.StartDate).ToArray()
                };
            });

            return summary
                .OrderBy(entity => entity.UserName)
                .AsQueryable();
        }
    }

    public class TimeoffStatusMonthCriteria : BaseFilterCriteria
    {
        public Instant Date { get; set; }
        public string UserName { get; set; }
        public IEnumerable<ApprovalStatus> Statuses { get; set; }
        public bool ShowAllUsers { get; set; }
    }
}
