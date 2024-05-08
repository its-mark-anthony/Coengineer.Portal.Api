using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Models
{
    public class ProjectDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public ProjectStatus? Status { get; set; }

        public Guid? ClientId { get; set; }

        public string ClientName { get; set; }

        public ContractModal? ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public Guid? PrincipalEngineerId { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public int? DisplayOrder { get; set; }

        public decimal? ActualHours { get; set; }

        public decimal? EstimatedHours { get; set; }

        public decimal? TotalContractValue { get; set; } // Original Contract Value

        public bool IsStarred { get; set; }

        public decimal? Retention { get; set; }

        public decimal? Variation { get; set; }

        public decimal? ContractValue { get; set; } //Adjusted Contract Value

        public Guid? PoApprovalPathId { get; set; }

        public Guid? TsApprovalPathId { get; set; }

        [JsonIgnore]
        public ICollection<ProjectTaskDto> Tasks { get; set; }

        public ICollection<ProjectBudgetDto> Budgets { get; set; }

        public Guid TenantId { get; set; }

        public Guid CompanyId { get; set; }

        [JsonIgnore]
        public List<ProjectResourceDto> ProjectResources { get; set; }
    }
}
