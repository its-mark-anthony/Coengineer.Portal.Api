using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentActionRequestDto
    {
        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public IEnumerable<AttachmentDto> Attachments { get; set; }
    }
}
