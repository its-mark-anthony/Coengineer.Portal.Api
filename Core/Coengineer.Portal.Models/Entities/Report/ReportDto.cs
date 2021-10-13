using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ReportDto : EntityBaseDto, IAuditableCreate
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public EntityType EntityType { get; set; }

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public string UserFullName => CreatedBy;
    }
}
