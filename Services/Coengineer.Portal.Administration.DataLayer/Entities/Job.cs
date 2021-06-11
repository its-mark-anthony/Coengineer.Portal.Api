using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Job : DbEntityBase, IDbEntityAuthorizeCompany
    {
        [Obsolete("Removed this once we deployed the postgresql changes in prod.")]
        public Guid? ResourceId { get; set; }

        [Obsolete("Removed this once we deployed the postgresql changes in prod.")]
        public object ResourceObject { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Information { get; set; }

        public JobType Type { get; set; }

        public JobStatus Status { get; set; }

        public object ReferenceObject { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public Guid? CompanyId { get; set; }

        public Company Company { get; set; }

        public virtual IEnumerable<JobTask> Tasks { get; set; }
    }
}
