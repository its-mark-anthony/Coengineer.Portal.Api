using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Attachment : DbEntityBase
    {
        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public Guid EntityId { get; set; }

        public AttachmentEntityType EntityType { get; set; }

        public string SavedFileName { get; set; }
    }
}
