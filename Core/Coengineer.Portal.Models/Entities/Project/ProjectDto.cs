using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public ProjectStatus Status { get; set; }

        public Guid? CompanyId { get; set; }

        public string CompanyName { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public string ProjectManagerName { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public decimal? EstimatedHours { get; set; }

        public decimal? ActualHours { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public int? DisplayOrder { get; set; }

        public IEnumerable<ProjectTaskDto> Tasks { get; set; }
    }
}
