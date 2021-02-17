using System;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public static class ApprovalHistoryUtility
    {
        public static ApprovalHistoryCreateDto CreateApprovalHistoryDto(
            ModuleCode moduleCode,
            ApprovalStatus status,
            Guid entityId,
            string comment,
            Guid? approverId = null)
        {
            return new ApprovalHistoryCreateDto()
            {
                ModuleCode = moduleCode,
                EntityId = entityId,
                ApproverId = approverId,
                Comment = comment,
                Status = status,
                ApprovedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            };
        }
    }
}
