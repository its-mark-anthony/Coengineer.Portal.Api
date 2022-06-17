using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectCloneDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Name { get; set; }

        [DefaultValue(null)]
        public string Code { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        [DefaultValue(null)]
        public Instant? StartDate { get; set; }

        [DefaultValue(null)]
        public Instant? EndDate { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public ProjectStatus Status { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public ContractModal ContractModal { get; set; }

        [DefaultValue(null)]
        public Guid? CompanyId { get; set; }

        [DefaultValue(Shared.BillingRate.None)]
        public BillingRate? BillingRate { get; set; }
    }
}
