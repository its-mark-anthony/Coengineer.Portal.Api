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
            var query = context.Users.AsNoTracking()
                .Where(entity => entity.Id.Equals(_criteria.UserId));

            var approvers = context.Approvers.AsNoTracking()
                .Where(approver => approver.UserId == UserContext.UserId)
                .Select(approver => approver.Id);

            var ownApprovalHistoriesQuery = context.ApprovalHistories.AsNoTracking()
                .Where(entity => query.Any(user => user.Id == entity.EntityReferenceId))
                .OrderBy(entity => entity.EntityId)
                    .ThenBy(entity => entity.TargetEntityType)
                        .ThenByDescending(entity => entity.CreatedOn);

            var ownPendingApprovals = ownApprovalHistoriesQuery.Where(source => !ownApprovalHistoriesQuery.Any(target =>
                    source.EntityId == target.EntityId &&
                    source.BatchNumber <= target.BatchNumber &&
                    source.CreatedOn < target.CreatedOn))
                .Where(history => history.EntityStatus.Equals(ApprovalStatus.WaitingForApproval));

            var orderedQuery = context.ApprovalHistories.AsNoTracking()
                .OrderByDescending(entity => entity.CreatedOn);

            var underMyApprovals = orderedQuery
                .Where(source => !orderedQuery.Any(target =>
                    source.EntityId == target.EntityId &&
                    source.BatchNumber <= target.BatchNumber &&
                    source.CreatedOn < target.CreatedOn))
                .Where(source => approvers.Any(approverId => source.NextApproverId == approverId));

            return query
                .Select(user => new UserStatusDto
                {
                    HasOwnPendingTimesheetApprovals = ownPendingApprovals.Any(approval => approval.TargetEntityType.Equals(EntityType.Timesheet)),
                    HasOwnPendingTimeoffApprovals = ownPendingApprovals.Any(approval => approval.TargetEntityType.Equals(EntityType.Timeoff)),

                    TimesheetPendingApprovals = underMyApprovals.Count(approval => approval.TargetEntityType == EntityType.Timesheet),
                    TimeoffPendingApprovals = underMyApprovals.Count(approval => approval.TargetEntityType == EntityType.Timeoff),
                    ProjectProcurementPendingApprovals = underMyApprovals.Count(approval => approval.TargetEntityType == EntityType.Procurement),
                    ProjectInvoicePendingApprovals = underMyApprovals.Count(approval => approval.TargetEntityType == EntityType.Invoice),
                });
        }
    }

    public class UserStatusCriteria
    {
        public Guid UserId { get; set; }
    }
}
