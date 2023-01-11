using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalHistoryPendingCloseCommand :
        IDbCommand2<ApprovalHistoryPendingCloseCommandModel>
    { }

    public class ApprovalHistoryPendingCloseCommand :
        DbCommandBase2<ApprovalHistoryPendingCloseCommandModel>,
        IApprovalHistoryPendingCloseCommand
    {
        private IEnumerable<ApprovalHistory> _approvalHistories;

        public ApprovalHistoryPendingCloseCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var closingHistories = new List<ApprovalHistory>();
            foreach (var entity in _approvalHistories)
            {
                // Up the BatchNumber to close the previous Waiting for Approval records
                var closeHistory = new ApprovalHistory()
                {
                    ActionStatus = ApprovalAction.Draft,
                    BatchNumber = entity.BatchNumber + 1,
                    EntityId = entity.EntityId,
                    TargetEntityType = entity.TargetEntityType,
                    Comment = "Close Previous Approval and reset to Draft.",
                    CreatorId = UserContext.UserId,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    CreatedBy = UserContext.FullName,
                    UserId = entity.UserId,
                    EntityReferenceId = entity.EntityReferenceId,
                    EntityStatus = ApprovalStatus.Drafted,
                };

                closingHistories.Add(closeHistory);
            }

            await DbContext.AddRangeAsync(closingHistories);
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _approvalHistories = context.ApprovalHistories
                .AsNoTracking()
                .Where(history => history.UserId.Equals(_cmd.UserId) &&
                    history.TargetEntityType.Equals(_cmd.TargetEntityType));

            var orderedQuery = _approvalHistories
                   .OrderByDescending(history => history.CreatedOn);

            _approvalHistories = orderedQuery
                .Where(history => !orderedQuery.Any(target =>
                    history.EntityId == target.EntityId &&
                    history.BatchNumber <= target.BatchNumber &&
                    history.CreatedOn < target.CreatedOn))
                .Where(history => history.EntityStatus.Equals(ApprovalStatus.WaitingForApproval));

            return !Equals(_approvalHistories, null) &&
                !Equals(_cmd.UserId, Guid.Empty);
        }
    }

    public class ApprovalHistoryPendingCloseCommandModel
    {
        public Guid UserId { get; set; }
        public EntityType TargetEntityType { get; set; }
    }
}
