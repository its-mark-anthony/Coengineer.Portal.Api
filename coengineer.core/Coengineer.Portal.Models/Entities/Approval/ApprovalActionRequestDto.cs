using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionRequestDto
    {
        /// <summary>
        /// NOTE: Default to currently user logged in if not provided from client side.
        /// This should only be applied on Draft, the rest of the approval histories
        /// will be based on last created history UserId
        /// </summary>
        public Guid? EntityUserId { get; set; }

        /// <summary>
        /// NOTE: To be used for Entity Module Approval Path
        ///  e.g. Procurement is under Project should send also Project Id to determine Approval Path settings
        /// will be based on last created history UserId
        /// </summary>
        public Guid? EntityReferenceId { get; set; }

        public Guid EntityId { get; set; }

        // Note: This is the Target Entity Type
        public EntityType EntityType { get; set; }

        public ApprovalAction Action { get; set; }

        public string Comment { get; set; }

        public Guid? ApproverSubStatusId { get; set; }

        [JsonIgnore]
        // Note: This item is used for skipping approval process of the entity
        public bool? IsAutoApproved { get; set; }

        // Under Entity Approval Path or User Approval Path
        public bool IsUnderEntityApprovalPath => 
            CommonUtility
            .GetEntityModuleApprovalPathTypes()
            .Contains(EntityType);

        public static ApprovalActionRequestDto CreateDraftRequest(
            Guid userId,
            Guid entityId,
            EntityType entityType)
        {
            return new ApprovalActionRequestDto()
            {
                Action = ApprovalAction.Draft,
                EntityId = entityId,
                Comment = string.Empty,
                EntityType = entityType,
                EntityUserId = userId
            };
        }

        public static ApprovalActionRequestDto CreateDraftRequest(
            Guid userId,
            Guid entityId,
            Guid entityReferenceId,
            EntityType entityType)
        {
            return new ApprovalActionRequestDto()
            {
                Action = ApprovalAction.Draft,
                EntityId = entityId,
                Comment = string.Empty,
                EntityType = entityType,
                EntityUserId = userId,
                EntityReferenceId = entityReferenceId
            };
        }

        public static ApprovalActionRequestDto CreateReopenRequest(
            Guid userId,
            Guid entityId,
            EntityType entityType)
        {
            return new ApprovalActionRequestDto()
            {
                Action = ApprovalAction.Reopen,
                EntityId = entityId,
                Comment = string.Empty,
                EntityType = entityType,
                EntityUserId = userId
            };
        }

        public static ApprovalActionRequestDto CreateSubmitRequest(
            Guid userId,
            Guid entityId,
            EntityType entityType)
        {
            return new ApprovalActionRequestDto()
            {
                Action = ApprovalAction.Submit,
                EntityId = entityId,
                Comment = string.Empty,
                EntityType = entityType,
                EntityUserId = userId
            };
        }

        public static IList<ApprovalActionRequestDto> CreateDraftAndSubmitRequest(
            Guid userId,
            Guid entityId,
            EntityType entityType)
        {
            var draftRequest = CreateDraftRequest(userId, entityId, entityType);
            var submitRequest = CreateSubmitRequest(userId, entityId, entityType);
            return new List<ApprovalActionRequestDto>() { draftRequest, submitRequest };
        }

        public static IList<ApprovalActionRequestDto> CreateReopenAndSubmitRequest(
            Guid userId,
            Guid entityId,
            EntityType entityType)
        {
            var draftRequest = CreateReopenRequest(userId, entityId, entityType);
            var submitRequest = CreateSubmitRequest(userId, entityId, entityType);
            return new List<ApprovalActionRequestDto>() { draftRequest, submitRequest };
        }
    }
}
