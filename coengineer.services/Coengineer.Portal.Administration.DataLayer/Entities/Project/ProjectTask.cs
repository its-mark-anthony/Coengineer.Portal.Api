using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectTask : DbEntityBase
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public bool AllowTimeEntry { get; set; }

        public int DisplayOrder { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public decimal? EstimatedHours { get; set; }

        public decimal? ActualHours { get; set; }       // TODO: Possibly removed when get all duration is OK

        public decimal? Cost { get; set; }

        public int? Level { get; set; }

        public Guid? ParentTaskId { get; set; }

        public virtual ProjectTask ParentTask { get; set; }

        public Guid ProjectId { get; set; }

        public virtual Project Project { get; set; }

        public virtual ICollection<ProjectTask> Tasks { get; set; }

        public Guid BudgetId { get; set; }

        public virtual ICollection<TimesheetEntry> TimesheetEntries { get; set; }
    }
}
