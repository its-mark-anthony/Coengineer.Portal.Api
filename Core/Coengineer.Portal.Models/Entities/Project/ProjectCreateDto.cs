using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectCreateDto
    {
        [PropertyRequired]
        public string Name { get; set; }

        public string Description { get; set; }

        [PropertyRequired]
        public string Code { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        [PropertyRequired]
        public ProjectStatus Status { get; set; }

        public Guid? CompanyId { get; set; }

        [PropertyRequired]
        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public decimal? TotalContractValue { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public int? DisplayOrder { get; set; }

        public EntityModuleApprovalPathCreateDto EntityModuleApprovalPath { get; set; }
    }
}
