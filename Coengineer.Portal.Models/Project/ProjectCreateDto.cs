using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectCreateDto
    {
        public string ProjectName { get; set; }

        public LocalDateTime StartDate { get; set; }

        public LocalDateTime EndDate { get; set; }

        public ProjectStatusCode Status { get; set; }

        public Guid CompanyId { get; set; }

        public Guid ProgramId { get; set; }

        public ProjectBillingType BillingType { get; set; }

        public BillingRateCode BillingRate { get; set; }

        public ProjectTimeExpenseCode TimeExpense { get; set; }

        public decimal TotalContractValue { get; set; }


        public Guid ProjectManagerId { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Billing { get; set; }
    }
}
