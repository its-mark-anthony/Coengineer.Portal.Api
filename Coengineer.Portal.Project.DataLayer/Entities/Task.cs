using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Project.DataLayer
{
    public class Task : DbEntityBase
    {
        public string TaskName { get; set; }

        public Guid ProjectId { get; set; }

        public Guid? ParentTaskId { get; set; }

        public bool IsLabel { get; set; }

        public virtual Project Project { get; set; }

        public virtual Task ParentTask { get; set; }
    }
}
