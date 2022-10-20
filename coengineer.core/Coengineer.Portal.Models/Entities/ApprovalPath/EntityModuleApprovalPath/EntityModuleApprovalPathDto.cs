using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathDto : EntityBaseDto, IAuditableCreate
    {
        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public ApprovalPathDetailsDto ApprovalPath { get; set; }

        public EntityType TargetEntityType { get; set; }

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
