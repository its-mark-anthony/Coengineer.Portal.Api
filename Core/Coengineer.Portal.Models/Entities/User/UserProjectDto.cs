using System;

namespace Coengineer.Portal.Models
{
    public class UserProjectDto : EntityBaseDto
    {
        public UserDto User { get; set; }

        public Guid ProjectId { get; set; }

        public ProjectDto Project { get; set; }
    }
}
