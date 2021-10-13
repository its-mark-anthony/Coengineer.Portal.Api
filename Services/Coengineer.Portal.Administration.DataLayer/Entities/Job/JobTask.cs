using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class JobTask : DbEventEntityBase
    {
        public Guid JobId { get; set; }

        public Guid ResourceId { get; set; }

        public object ResourceObject { get; set; }

        public int EctInSeconds { get; set; }

        public string Description { get; set; }

        public string Information { get; set; }

        public JobStatus Status { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }
    }
}
