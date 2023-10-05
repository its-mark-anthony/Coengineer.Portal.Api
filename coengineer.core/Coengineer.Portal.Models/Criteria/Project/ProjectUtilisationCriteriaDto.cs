using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectUtilisationCriteriaDto : BaseFilterCriteria
    {
        public List<Guid> ProjectIds { get; set; }
        public Instant? StartDate { get; set; }
        public Instant? EndDate { get; set; }
    }
}
