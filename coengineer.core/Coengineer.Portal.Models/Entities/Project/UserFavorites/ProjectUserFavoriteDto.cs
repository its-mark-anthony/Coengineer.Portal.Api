using System;

namespace Coengineer.Portal.Models
{
    public class ProjectUserFavoriteDto : EntityBaseDto
    {
        public Guid UserId { get; set; }

        public Guid ProjectId { get; set; }

        public ProjectDto Project { get; set; }

        public UserDto User { get; set; }
    }
}