using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobsCriteria : JobsCriteriaDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Information { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public Guid? CreatorId { get; set; }
    }
}
