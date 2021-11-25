using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentDto : EntityBaseDto
    {
        public string FileName { get; set; }

        public string MimeType { get; set; }

        public string FileUrl { get; set; }

        public byte[] Content { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }
}
