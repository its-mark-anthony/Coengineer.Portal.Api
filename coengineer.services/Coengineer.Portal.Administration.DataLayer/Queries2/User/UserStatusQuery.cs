using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserStatusQuery :
        IDbQuery2<UserStatusDto, UserStatusCriteria>
    { }

    public class UserStatusQuery :
        DbQueryBase2<UserStatusDto, UserStatusCriteria>,
        IUserStatusQuery
    {

        public UserStatusQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<UserStatusDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Users
                .Where(entity => entity.Id.Equals(_criteria.UserId))
                .AsNoTracking();

            var approvalHistoriesQuery = context.ApprovalHistories
                .Where(entity => query.Any(user => user.Id == entity.EntityReferenceId))
                .OrderBy(entity => entity.EntityId)
                    .ThenBy(entity => entity.TargetEntityType)
                        .ThenByDescending(entity => entity.CreatedOn)
                .AsNoTracking();

            var pendingApprovals = approvalHistoriesQuery.Where(source => !approvalHistoriesQuery.Any(target =>
                    source.EntityId == target.EntityId &&
                    source.BatchNumber <= target.BatchNumber &&
                    source.CreatedOn < target.CreatedOn))
                .Where(history => history.EntityStatus.Equals(ApprovalStatus.WaitingForApproval));

            return query
                .Select(user => new UserStatusDto
                {
                    HasPendingTimesheetApprovals = pendingApprovals.Any(approval => approval.TargetEntityType.Equals(EntityType.Timesheet)),
                    HasPendingTimeoffApprovals = pendingApprovals.Any(approval => approval.TargetEntityType.Equals(EntityType.Timeoff)),
                });
        }
    }

    public class UserStatusCriteria
    {
        public Guid UserId { get; set; }
    }
}
