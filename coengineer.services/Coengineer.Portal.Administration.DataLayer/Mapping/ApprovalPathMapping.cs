using Coengineer.Portal.Models;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ApprovalPathMapping
    {
        public static ApprovalPathDto MapToApprovalPathDto(ApprovalPath approvalPath)
        {
            return approvalPath == null ? null : new ApprovalPathDto
            {
                Id = approvalPath.Id,
                Name = approvalPath.Name,
                Description = approvalPath.Description,
                CreatedOn = approvalPath.CreatedOn,
                CreatorId = approvalPath.CreatorId,
                CreatedBy = approvalPath.CreatedBy
            };
        }

        public static ApprovalPathDetailsDto MapToApprovalPathDetailsDto(ApprovalPath approvalPath)
        {
            return approvalPath == null ? null : new ApprovalPathDetailsDto
            {
                Id = approvalPath.Id,
                Name = approvalPath.Name,
                Description = approvalPath.Description,
                CreatedOn = approvalPath.CreatedOn,
                CreatorId = approvalPath.CreatorId,
                CreatedBy = approvalPath.CreatedBy,
                ApprovalPathItems = approvalPath.ApprovalPathItems?.Select(
                    item => MapToApprovalPathItemDto(item))
            };
        }

        public static ApprovalPathItemDto MapToApprovalPathItemDto(ApprovalPathItem item)
        {
            return item == null ? null : new ApprovalPathItemDto
            {
                Id = item.Id,
                ApprovalPathId = item.ApprovalPathId,
                ApproverId = item.ApproverId,
                ApprovalOrderNumber = item.ApprovalOrderNumber,
                Approver = ApproverMapping.MapToApproverDto(item.Approver),
                IsActive = item.IsActive,
                CreatedOn = item.CreatedOn,
                CreatorId = item.CreatorId,
                CreatedBy = item.CreatedBy
            };
        }
    }
}
