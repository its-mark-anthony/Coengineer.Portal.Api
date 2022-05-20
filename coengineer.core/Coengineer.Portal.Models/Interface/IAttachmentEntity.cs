using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public interface IAttachmentEntity
    {
        ICollection<AttachmentDto> Attachments { get; set; }
    }
}
