using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Name { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public string Code { get; set; }

        [DefaultValue(null)]
        public Instant? StartDate { get; set; }

        [DefaultValue(null)]
        public Instant? EndDate { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public ProjectStatus Status { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid CompanyId { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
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

        public ProjectApprovalPathSaveDto EntityModuleApprovalPath { get; set; }
    }
}
