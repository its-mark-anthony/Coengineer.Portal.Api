using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class EntityModuleApprovalPathMapping
    {
        public static EntityModuleApprovalPathDto MapToEntityModuleApprovalPathDto(EntityModuleApprovalPath entity)
        {
            return entity == null ? null : new EntityModuleApprovalPathDto
            {
                Id = entity.Id,
                EntityId = entity.EntityId,
                EntityType = entity.EntityType,
                ApprovalPath = ApprovalPathMapping.MapToApprovalPathDetailsDto(entity.ApprovalPath),
                TargetEntityType = entity.TargetEntityType,
                CreatedOn = entity.CreatedOn,
                CreatorId = entity.CreatorId,
                CreatedBy = entity.CreatedBy
            };
        }
    }
}
