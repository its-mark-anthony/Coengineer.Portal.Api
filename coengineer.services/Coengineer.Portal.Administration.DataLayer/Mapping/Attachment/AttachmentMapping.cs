using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class AttachmentMapping
    {
        public static AttachmentDto MapToAttachmentDto(Attachment attachment)
        {
            return attachment == null ? null : new AttachmentDto
            {
                Id = attachment.Id,
                FileName = attachment.FileName,
                FileUrl = attachment.FileUrl,
                EntityId = attachment.EntityId,
                EntityType = attachment.EntityType,
                SavedFileName = attachment.SavedFileName
            };
        }
    }
}
