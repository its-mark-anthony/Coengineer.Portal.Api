using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectCloneDto
    {
        [PropertyRequired]
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        [PropertyRequired]
        public ProjectStatus Status { get; set; }

        [PropertyRequired]
        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public Guid? CompanyId { get; set; }
    }
}
