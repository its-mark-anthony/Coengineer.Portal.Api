using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : ProjectDto
    {
        public BillingType BillingType { get; set; }

        public BillingRate BillingRate { get; set; }

        public TimeExpense TimeExpense { get; set; }

        public decimal TotalContractValue { get; set; }

        public CompanyDetailsDto Company { get; set; }

        public ProjectManagerDetailsDto ProjectManager { get; set; }

        public UserDto User { get; set; }

        public IEnumerable<ProjectTaskDto> Tasks { get; set; }
    }
}
