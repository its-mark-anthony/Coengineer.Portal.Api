using System;
using System.ComponentModel;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectUpdateDto
    {
        public string Name { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        public string Code { get; set; }

        [DefaultValue(null)]
        public Instant? StartDate { get; set; }

        [DefaultValue(null)]
        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public Guid CompanyId { get; set; }

        public ContractModal ContractModal { get; set; }

        [DefaultValue(Shared.BillingRate.None)]
        public BillingRate? BillingRate { get; set; }

        [DefaultValue(Shared.BillingType.None)]
        public BillingType? BillingType { get; set; }

        [DefaultValue(0)]
        public decimal? TotalContractValue { get; set; }

        [DefaultValue(null)]
        public Guid? ProjectManagerId { get; set; }

        [DefaultValue(null)]
        public decimal? Cost { get; set; }

        [DefaultValue(null)]
        public decimal? Billing { get; set; }

        public ProjectApprovalPathSaveDto ApprovalPath { get; set; }
    }
}
