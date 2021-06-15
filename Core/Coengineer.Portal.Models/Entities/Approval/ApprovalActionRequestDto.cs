using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionRequestDto
    {
        /// <summary>
        /// NOTE: This should be populated during Draft
        /// </summary>
        public Guid? UserId { get; set; }

        public Guid EntityId { get; set; }

        public ModuleCode EntityType { get; set; }

        public ApprovalAction Action { get; set; }

        public string Comment { get; set; }

        public static ApprovalActionRequestDto CreateDraftRequest(
            Guid userId,
            Guid entityId,
            ModuleCode entityType)
        {
            return new ApprovalActionRequestDto()
            {
                Action = ApprovalAction.Draft,
                EntityId = entityId,
                Comment = string.Empty,
                EntityType = entityType,
                UserId = userId
            };
        }

        public static ApprovalActionRequestDto CreateSubmitRequest(
            Guid userId,
            Guid entityId,
            ModuleCode entityType)
        {
            return new ApprovalActionRequestDto()
            {
                Action = ApprovalAction.Submit,
                EntityId = entityId,
                Comment = string.Empty,
                EntityType = entityType,
                UserId = userId
            };
        }

        public static IList<ApprovalActionRequestDto> CreateDraftAndSubmitRequest(
            Guid userId,
            Guid entityId,
            ModuleCode entityType)
        {
            var draftRequest = CreateDraftRequest(userId, entityId, entityType);
            var submitRequest = CreateSubmitRequest(userId, entityId, entityType);
            return new List<ApprovalActionRequestDto>() { draftRequest, submitRequest };
        }
    }
}
