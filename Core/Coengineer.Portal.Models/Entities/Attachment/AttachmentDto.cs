using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coengineer.Portal.Models
{
    public class AttachmentDto
    {
        public Guid Id { get; set; }

        public string FileName { get; set; }

        public string MimeType { get; set; }

        public string FileUrl { get; set; }

        public string Content { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }
}
