using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectCreateDto : EntityBaseDto
    {
        public string ProjectName { get; set; }

        public LocalDateTime StartDate { get; set; }

        public LocalDateTime EndDate { get; set; }

        public ProjectStatusCode Status { get; set; }

        public Guid Client { get; set; }

        public Guid Program { get; set; }

        public ProjectBillingType BillingType { get; set; }

        public BillingRateCode BillingRate { get; set; }

        public ProjectTimeExpenseCode TimeExpense { get; set; }

        public decimal TotalContractValue { get; set; }
    }
}
