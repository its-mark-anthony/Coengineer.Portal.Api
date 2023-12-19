using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class DownloadZipAttachmentsCriteriaDto
    {
        public string FileName { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }
}
