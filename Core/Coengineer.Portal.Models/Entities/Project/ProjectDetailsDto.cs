using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : ProjectDto
    {
        public decimal? TotalContractValue { get; set; }

        public CompanyDto Company { get; set; }

        public ProjectManagerDetailsDto ProjectManager { get; set; }

        public UserDto User { get; set; }
    }
}
