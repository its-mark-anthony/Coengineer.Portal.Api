using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalStatusCreateCmd :
        IDbCommand2<ApprovalStatusCreateCommandModel, IdResponseDto>
    { }

    public class ApprovalStatusCreateCmd :
        DbCommandBase2<ApprovalStatusCreateCommandModel, IdResponseDto>,
        IApprovalStatusCreateCmd
    {
        private readonly IApprovalApproversStatusQuery approvalApproversStatusQuery;

        public ApprovalStatusCreateCmd(AdministrationDbContext dbContext,
            IApprovalApproversStatusQuery approvalApproversStatusQuery)
            : base(dbContext, dbContext.UserContext)
        {
            this.approvalApproversStatusQuery = approvalApproversStatusQuery;
        }

        protected override async Task BuildCommandAsync()
        {
            var context = DbContext as AdministrationDbContext;
            var approverStatus = context.ApprovalPathItemStatuses.AsNoTracking()
                            .FirstOrDefault(item => item.Id == _cmd.ApprovalStatusPatch.ApproverSubStatusId);
            if (approverStatus == null)
                throw new DatabaseAccessException(CommandStatus.ValidationFailed, $"Sub status is not found.");

            var createEntity = new ApprovalHistoryStatus
            {
                ApprovalHistoryId = _cmd.ApprovalHistoryId,
                SubStatus = approverStatus?.SubStatus,
                CreatorId = context.UserContext.UserId,
                CreatedBy = context.UserContext.FullName,
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
            };

            await context.AddAsync(createEntity);

            _result.Id = createEntity.Id;
        }

        protected override bool ValidateModel()
        {
            // Validate sa SubStatus if within Next Approver
            var approverStatuses = approvalApproversStatusQuery.GetQuery(new ApprovalApproversStatusQueryFilter
            {
                ApprovalHistoryId = _cmd.ApprovalHistoryId,
                TargetEntityType = _cmd.ApprovalStatusPatch.EntityType,
            });
            if (approverStatuses.IsNullOrEmpty())
            {
                throw new DatabaseAccessException(CommandStatus.ValidationFailed, $"Approver Statuses is not found.");
            }

            if (!approverStatuses.Any(a => a.Id == _cmd.ApprovalStatusPatch.ApproverSubStatusId))
            {
                throw new DatabaseAccessException(CommandStatus.ValidationFailed, $"Selected Approver Sub Status is not within the next Approver list.");
            }

            return !_cmd.ApprovalHistoryId.Equals(Guid.Empty);
        }
    }

    public class ApprovalStatusCreateCommandModel
    {
        public Guid ApprovalHistoryId { get; set; }

        public ApprovalStatusPatchDto ApprovalStatusPatch { get; set; }
    }
}
