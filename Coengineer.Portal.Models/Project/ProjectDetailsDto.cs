using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : ProjectDto
    {
        public ProjectBillingType BillingType { get; set; }

        public BillingRateCode BillingRate { get; set; }

        public ProjectTimeExpenseCode TimeExpense { get; set; }

        public decimal TotalContractValue { get; set; }
    }
}
