using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration
{
    public class Job : DbEntityBase
    {
        public Guid ResourceId { get; set; }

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
    }
}
