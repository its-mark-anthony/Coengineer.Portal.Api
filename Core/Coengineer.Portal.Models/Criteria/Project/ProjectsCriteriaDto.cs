using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectsCriteriaDto : EntityBaseCriteria
    {
        public string Name { get; set; }

        public string CompanyName { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public IEnumerable<ProjectStatus> Statuses { get; set; }
    }
}
