using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : ProjectDto
    {
        public BillingType BillingType { get; set; }

        public BillingRate BillingRate { get; set; }

        public TimeExpense TimeExpense { get; set; }

        public decimal TotalContractValue { get; set; }
    }
}
