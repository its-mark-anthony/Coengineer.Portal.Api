using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentUploadJobDto : JobReferenceDto
    {
        public Guid? Id { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public string FileName { get; set; }

        public byte[] Content { get; set; }

    }
}
