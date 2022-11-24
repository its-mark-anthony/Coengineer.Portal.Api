using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectResource : DbEntityBase
    {
        public Guid ProjectId { get; set; }

        public Guid ProjectTaskId { get; set; }

        public Guid UserId { get; set; }

        public virtual ProjectTask Task { get; set; }

        public virtual Project Project { get; set; }

        public virtual User User { get; set; }
    }
}
