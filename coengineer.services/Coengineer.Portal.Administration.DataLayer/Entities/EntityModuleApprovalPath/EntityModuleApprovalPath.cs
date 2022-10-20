using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class EntityModuleApprovalPath : DbEntityBase
    {
        public Guid ApprovalPathId { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public EntityType TargetEntityType { get; set; }

        public virtual ApprovalPath ApprovalPath { get; set; }
    }
}
