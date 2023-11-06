using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Job : DbEventEntityBase, IEntityCompanyAuthorized
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Information { get; set; }

        public JobType Type { get; set; }

        public JobStatus Status { get; set; }

        public object ReferenceObject { get; set; }

        public Instant StartDate { get; set; }

        public Instant? EndDate { get; set; }

        /* Company Id coming from authentication */
        public Guid? CompanyId { get; set; }

        public virtual ICollection<JobTask> Tasks { get; set; }
    }
}
