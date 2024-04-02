using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class AttachmentUploadDto
    {
        public Guid? Id { get; set; }

        public Guid EntityId { get; set; }

        public AttachmentEntityType EntityType { get; set; }

        public string FileName { get; set; }

        public byte[] Content { get; set; }

        private string _savedFileName;
        public string SavedFileName
        {
            get
            {
                if (string.IsNullOrEmpty(_savedFileName))
                {
                    return FileName;
                }
                return _savedFileName;
            }

            set { _savedFileName = value; }
        }

        public string FileUrl { get; set; }
    }
}
