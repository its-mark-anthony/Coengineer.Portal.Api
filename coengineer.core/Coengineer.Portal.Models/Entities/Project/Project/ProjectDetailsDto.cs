using System;

namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : ProjectDto
    {
        public ClientDto Client { get; set; }

        public ProjectManagerDetailsDto ProjectManager { get; set; }

        public UserDto User { get; set; }

        public ProjectContactDto ProjectContact { get; set; }

        public ProjectContactDto AccountContact { get; set; }

        public string Abn { get; set; }

        public string Trading_As { get; set; }

        public UserDto PrincipalEngineer { get; set; }

        public Guid? TsApprovalPathId { get; set; }
    }
}