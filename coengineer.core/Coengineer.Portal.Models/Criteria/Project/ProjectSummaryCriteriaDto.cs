using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectSummaryCriteriaDto : BaseFilterCriteria
    {
        public List<Guid> ClientIds { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}
