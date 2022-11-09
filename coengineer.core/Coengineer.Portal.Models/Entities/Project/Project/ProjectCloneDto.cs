using System;
using System.ComponentModel;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectCloneDto
    {
        public string Name { get; set; }

        [DefaultValue(null)]
        public string Code { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        [DefaultValue(null)]
        public Instant? StartDate { get; set; }

        [DefaultValue(null)]
        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public ContractModal ContractModal { get; set; }

        [DefaultValue(null)]
        public Guid? CompanyId { get; set; }

        [DefaultValue(Shared.BillingRate.None)]
        public BillingRate? BillingRate { get; set; }
    }
}
