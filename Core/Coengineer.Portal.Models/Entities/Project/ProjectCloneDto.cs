using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectCloneDto
    {
        [PropertyRequiredAttribute]
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        [PropertyRequiredAttribute]
        public ProjectStatus Status { get; set; }

        [PropertyRequiredAttribute]
        public BillingType BillingType { get; set; }

        public BillingRate? BillingRate { get; set; }
    }
}
