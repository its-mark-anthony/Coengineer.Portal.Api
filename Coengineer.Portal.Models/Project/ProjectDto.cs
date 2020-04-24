using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectDto : EntityBaseDto
    {
        public string ProjectName { get; set; }

        public LocalDateTime StartDate { get; set; }

        public LocalDateTime EndDate { get; set; }

        public ProjectStatusCode Status { get; set; }

        public Guid CompanyId { get; set; }

        public Guid ProjectManagerId { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Billing { get; set; }

        public IEnumerable<TaskDto> Tasks { get; set; }
    }
}
