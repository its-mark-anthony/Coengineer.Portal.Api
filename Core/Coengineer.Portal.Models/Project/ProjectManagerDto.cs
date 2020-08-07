using System;

namespace Coengineer.Portal.Models
{
    public class ProjectManagerDto : EntityBaseDto
    {
        public Guid UserId { get; set; }

        public string UserFullName { get; set; }
    }
}
