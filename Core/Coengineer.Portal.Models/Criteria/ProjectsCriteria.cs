using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectsCriteria : EntityBaseCriteria
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public IEnumerable<ProjectStatus> Statuses { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public bool IncludeActualHours { get; set; }

        public bool IncludeTasks { get; set; }


        public bool SortProjects { get; set; }

        public bool SortTasks { get; set; }
    }
}
