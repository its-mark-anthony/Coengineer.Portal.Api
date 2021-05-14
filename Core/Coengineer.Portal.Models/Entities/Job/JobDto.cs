using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobDto : EntityBaseDto, IAuditableCreate, IAutditableUpdate
    {
        public Guid? ResourceId { get; set; }

        public object ResourceObject { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Information { get; set; }

        public JobType Type { get; set; }

        public JobStatus Status { get; set; }

        public Guid CompanyId { get; set; }

        public string CompanyName { get; set; }

        public object ReferenceObject { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public Instant? UpdatedOn { get; set; }

        public Guid? UpdaterId { get; set; }

        public string UpdatedBy { get; set; }
    }
}
