using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectCashflowCriteriaDto : BaseFilterCriteria
    {
        public List<Guid> ProjectIds { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public Instant? StartDate { get; set; }
        public Instant? EndDate { get; set; }
    }
}
