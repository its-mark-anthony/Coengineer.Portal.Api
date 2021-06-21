using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobsCriteria : EntityBaseCriteria
    {
        public ICollection<JobStatus> Statuses { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Information { get; set; }

        public JobType? Type { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public Guid? CreatorId { get; set; }
    }
}
