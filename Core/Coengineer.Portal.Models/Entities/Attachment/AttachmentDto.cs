using System;
using System.Text.Json.Serialization;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentDto : EntityBaseDto
    {
        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public string Content { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public string SavedFileName { get; set; }
    }
}
