using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobsCriteria : EntityBaseCriteria
    {
        public string Description { get; set; }

        public string InitiatorName { get; set; }

        public string CompanyName { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }
    }
}
