using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectCashflowCriteriaDto : BaseFilterCriteria
    {
        public List<Guid> ProjectIds { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}
