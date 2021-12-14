using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coengineer.Portal.Models
{
    public class AttachmentRequestDto
    {
        public Guid? Id { get; set; }

        public string FileName { get; set; }

        public string MimeType { get; set; }

        public string Base64Contents { get; set; }

        public bool HasContent => !string.IsNullOrEmpty(Base64Contents);

        public bool IsExisting => Id.HasValue;
    }
}
