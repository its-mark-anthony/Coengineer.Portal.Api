using System;
using System.Collections.Generic;
using System.Linq;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectTaskDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public bool AllowTimeEntry { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public decimal? EstimatedHours { get; set; }

        public decimal? ActualHours { get; set; }

        public decimal? Cost { get; set; }

        public int? DisplayOrder { get; set; }

        public int? Level { get; set; }

        public Guid? ProjectId { get; set; }

        public Guid? ParentTaskId { get; set; }

        public virtual IEnumerable<ProjectTaskDto> Tasks { get; set; }

        public decimal TotalActualHours
        {
            get
            {
                var totalActualHours = ActualHours.HasValue ? ActualHours.Value : 0;
                if (Tasks != null && Tasks.Any())
                {
                    foreach (var task in Tasks)
                        totalActualHours += task.TotalActualHours;
                }
                return totalActualHours;
            }
        }
    }
}
