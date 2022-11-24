using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Project : DbEntityBase
    {
        public Guid? CompanyId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public decimal? TotalContractValue { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public int? DisplayOrder { get; set; }

        public virtual ICollection<ProjectTask> Tasks { get; set; }

        public virtual ICollection<ProjectBudget> Budgets { get; set; }

        public virtual ICollection<ProjectResource> ProjectResources { get; set; }

        public virtual ICollection<UserProject> UserProjects { get; set; }

        public virtual IEnumerable<EntityModuleApprovalPath> EntityModuleApprovalPaths { get; set; }
    }
}
