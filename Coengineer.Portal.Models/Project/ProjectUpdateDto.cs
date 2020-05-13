using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectUpdateDto
    {
        public string Name { get; set; }

        public LocalDateTime StartDate { get; set; }

        public LocalDateTime EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public Guid CompanyId { get; set; }

        public Guid ProgramId { get; set; }

        public BillingType BillingType { get; set; }

        public BillingRate BillingRate { get; set; }

        public TimeExpense TimeExpense { get; set; }

        public decimal TotalContractValue { get; set; }


        public Guid ProjectManagerId { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Billing { get; set; }
    }
}
