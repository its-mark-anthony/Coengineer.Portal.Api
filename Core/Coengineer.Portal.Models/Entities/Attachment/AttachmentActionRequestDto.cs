using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentActionRequestDto
    {
        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public AttachmentAction Action { get; set; }

        public string FileName { get; set; }

        public string MimeType { get; set; }

        public byte[] Content { get; set; }
    }
}
