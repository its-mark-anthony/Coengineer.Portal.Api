using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ApprovalHistoryMapping
    {
        public static ApprovalHistoryDto MapToApproverHistoryDto(ApprovalHistory approvalHistory)
        {
            return approvalHistory == null ? null : new ApprovalHistoryDto
            {
                Id = approvalHistory.Id,
                UserId = approvalHistory.UserId,
                EntityReferenceId = approvalHistory.EntityReferenceId,
                EntityId = approvalHistory.EntityId,
                EntityStatus = approvalHistory.EntityStatus,
                ActionStatus = approvalHistory.ActionStatus,
                Comment = approvalHistory.Comment,
                TargetEntityType = approvalHistory.TargetEntityType,
                BatchNumber = approvalHistory.BatchNumber,
                CreatedBy = approvalHistory.CreatedBy,
                CreatorId = approvalHistory.CreatorId,
                CreatedOn = approvalHistory.CreatedOn,
                NextApprover = approvalHistory.NextApprover,
                SubStatus = approvalHistory.LatestStatus?.SubStatus,
            };
        }
    }
}
