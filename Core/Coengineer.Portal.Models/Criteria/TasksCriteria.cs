using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TasksCriteria : EntityBaseCriteria
    {
        public Guid? ProjectId { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public bool IncludeActualHours { get; set; }

        public bool IncludeTasks { get; set; }

        public bool SortTasks { get; set; }
    }
}
