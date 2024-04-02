using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentDto : EntityBaseDto
    {
        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public string Content { get; set; }

        public string ContentType => FileUtility.GetMimeType(FileName);

        public Guid EntityId { get; set; }

        public AttachmentEntityType EntityType { get; set; }

        public string SavedFileName { get; set; }
    }
}
