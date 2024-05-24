using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectPatchDto : IPatchable
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public ProjectStatus? Status { get; set; }

        public Guid? ClientId { get; set; }

        public ContractModal? ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public decimal? TotalContractValue { get; set; } // Original Contract Value

        public Guid? ProjectManagerId { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public bool? IsStarred { get; set; }

        public decimal? Retention { get; set; }

        public decimal? Variation { get; set; }

        public decimal? ContractValue { get; set; } //Adjusted Contract Value

        public string Abn { get; set; }

        public string TradingAs { get; set; }

        public Guid? PrincipalEngineerId { get; set; }

        public Guid? TsApprovalPathId { get; set; }

        public decimal? InvoiceThreshold { get; set; }

        public decimal? ProcurementThreshold { get; set; }

        public ProjectApprovalPathSaveDto ApprovalPath { get; set; }
    }
}
