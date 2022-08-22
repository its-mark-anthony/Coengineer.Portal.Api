using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class AttachmentUploadRequestsDto : JobReferenceDto
    {
        public IEnumerable<AttachmentUploadDto> Attachments { get; set; }
    }
}
