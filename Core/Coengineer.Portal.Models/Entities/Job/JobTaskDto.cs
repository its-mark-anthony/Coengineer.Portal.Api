using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobTaskDto : EntityBaseDto
    {
        public Guid ResourceId { get; set; }

        public Guid? EventId { get; set; }

        public object ResourceObject { get; set; }

        public int EctInSeconds { get; set; }

        public string Description { get; set; }

        public string Information { get; set; }

        public JobStatus Status { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }
    }
}
