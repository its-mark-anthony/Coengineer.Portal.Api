using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectTask : DbEntityBase
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public bool AllowTimeEntry { get; set; }

        public int DisplayOrder { get; set; }

        public Guid? ParentTaskId { get; set; }

        public virtual ProjectTask ParentTask { get; set; }

        public Guid ProjectId { get; set; }

        public virtual Project Project { get; set; }

        public Guid BudgetId { get; set; }

        public virtual ICollection<ProjectTask> Tasks { get; set; } // TODO: remove this when we update the func of cloning

        public virtual ICollection<TimesheetEntry> TimesheetEntries { get; set; }
    }
}
