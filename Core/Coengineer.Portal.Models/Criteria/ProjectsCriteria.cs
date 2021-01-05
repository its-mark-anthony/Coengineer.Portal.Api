using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectsCriteria : EntityBaseCriteria
    {
        public string Name { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }


        public bool IncludeTasks { get; set; }

        
        public bool SortProjects { get; set; }

        public bool SortTasks { get; set; }
    }
}
