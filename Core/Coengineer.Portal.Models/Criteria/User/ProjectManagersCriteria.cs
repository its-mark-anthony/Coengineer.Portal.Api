using System;

namespace Coengineer.Portal.Models
{
    public class ProjectManagersCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public bool IncludeUser { get; set; }

        public bool IncludeUserProjectManagers { get; set; }
    }
}
