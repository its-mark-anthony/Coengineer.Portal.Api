using System;

namespace Coengineer.Portal.Models
{
    public class AttachmentRequestDto
    {
        public Guid? Id { get; set; }

        public string FileName { get; set; }

        public string Base64Contents { get; set; }

        public bool HasContent => !string.IsNullOrEmpty(Base64Contents);

        public bool IsExisting => Id.HasValue;
    }
}
