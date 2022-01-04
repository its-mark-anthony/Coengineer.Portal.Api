using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectDurationMonth : DbEntityBase
    {
        public Guid ProjectId { get; set; }

        public string Month { get; set; }

        public virtual ProjectDurationMonth DurationMonth { get; set; }
    }
}
