using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectsCriteriaDto : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public IEnumerable<ProjectStatus> Statuses { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public Guid? CompanyId { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public string CompanyName { get; set; }

        public bool ShowAllProjects { get; set; }

        public bool ShowAllByTenant { get; set; }

        public bool? IsListingOnly { get; set; }
    }
}
