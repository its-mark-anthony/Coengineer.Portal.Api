using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Attachment : DbEntityIdBase
    {
        public string FileName { get; set; }

        public string MimeType { get; set; }

        public string FileUrl { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }
}
