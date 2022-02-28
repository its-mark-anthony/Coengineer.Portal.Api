using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectTaskUpdateDto
    {
        [PropertyRequired]
        public string Name { get; set; }

        [PropertyRequired]
        public string Code { get; set; }

        public string Description { get; set; }

        [PropertyRequired]
        public bool AllowTimeEntry { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public decimal? EstimatedHours { get; set; }

        public decimal? Cost { get; set; }

        public Guid? ParentTaskId { get; set; }
    }
}
