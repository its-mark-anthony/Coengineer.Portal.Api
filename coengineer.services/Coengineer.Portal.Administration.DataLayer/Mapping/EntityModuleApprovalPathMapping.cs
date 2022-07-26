using Coengineer.Portal.Models;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class EntityModuleApprovalPathMapping
    {
        public static EntityModuleApprovalPathDto MapToEntityModuleApprovalPathDto(EntityModuleApprovalPath entity)
        {
            return entity == null ? null : new EntityModuleApprovalPathDto
            {
                Id = entity.Id,
                EntityId = entity.Id,
                EntityType = entity.EntityType,
                ApprovalPath = ApprovalPathMapping.MapToApprovalPathDto(entity.ApprovalPath),
                Module = ModuleMapping.MapToModuleDto(entity.Module),
                CreatedOn = entity.CreatedOn,
                CreatorId = entity.CreatorId,
                CreatedBy = entity.CreatedBy
            };
        }
    }
}
