using System;

namespace Coengineer.Portal.Models
{
    public class TasksCriteria : EntityBaseCriteria
    {
        public Guid? ProjectId { get; set; }


        public bool IncludeTasks { get; set; }


        public bool SortTasks { get; set; }
    }
}
