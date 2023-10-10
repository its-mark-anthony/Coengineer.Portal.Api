using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectRevenueCriteriaDto : BaseFilterCriteria
    {
        public List<Guid> ProjectIds { get; set; }

        public TimePeriodType? Type { get; set; }

        public Instant? StartDate { get; set; }
        public Instant? EndDate { get; set; }
    }
}
