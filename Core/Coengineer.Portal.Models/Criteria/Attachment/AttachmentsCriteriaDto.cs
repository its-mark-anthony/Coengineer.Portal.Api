using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentsCriteriaDto : EntityBaseCriteria
    {
        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }
    }
}
