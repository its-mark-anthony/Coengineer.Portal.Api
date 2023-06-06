using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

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

        public virtual ICollection<ProjectTask> Tasks { get; set; }

        public virtual ICollection<TimesheetEntry> TimesheetEntries { get; set; }

        [NotMapped]
        public List<TimesheetEntry> AllTimesheetEntries
        {
            get
            {
                var entries = new List<TimesheetEntry>();
                entries.AddRange(TimesheetEntries);

                if (!Tasks.IsNullOrEmpty())
                    foreach (var task in Tasks)
                        entries.AddRange(task.AllTimesheetEntries);

                return entries;
            }
        }
    }
}
