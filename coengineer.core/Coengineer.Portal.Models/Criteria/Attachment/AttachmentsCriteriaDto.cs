using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentsCriteriaDto : BaseFilterCriteria
    {
        public Guid? EntityId { get; set; }

        public AttachmentEntityType? EntityType { get; set; }
    }
}
