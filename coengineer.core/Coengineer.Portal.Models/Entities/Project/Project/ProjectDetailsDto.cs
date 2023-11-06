using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : ProjectDto
    {
        public ClientDto Client { get; set; }

        public ProjectManagerDetailsDto ProjectManager { get; set; }

        public UserDto User { get; set; }

    }
}