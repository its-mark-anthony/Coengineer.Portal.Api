using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Project : DbEntityBase, IDbTenant, IDbCompany
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public decimal? TotalContractValue { get; set; } // Orginal Contract Value

        public Guid? ClientId { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public int? DisplayOrder { get; set; }

        public decimal? Retention { get; set; }

        public decimal? Variation { get; set; }

        public decimal? ContractValue { get; set; } // Adjusted Contract Value

        public string Abn { get; set; }

        public string TradingAs { get; set; }

        public Guid? PrincipalEngineerId { get; set; }

        public Guid? TsApprovalPathId { get; set; }

        public decimal InvoiceThreshold { get; set; }

        public decimal ProcurementThreshold { get; set; }

        public virtual ICollection<ProjectTask> Tasks { get; set; }

        public virtual ICollection<ProjectBudget> Budgets { get; set; }

        public virtual ICollection<ProjectResource> ProjectResources { get; set; }

        public virtual ICollection<UserProject> UserProjects { get; set; }

        public virtual IEnumerable<EntityModuleApprovalPath> EntityModuleApprovalPaths { get; set; }

        public virtual ICollection<ProjectContact> ProjectContacts { get; set; }

        /* Multi-Tenancy */ 
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
    }
}
