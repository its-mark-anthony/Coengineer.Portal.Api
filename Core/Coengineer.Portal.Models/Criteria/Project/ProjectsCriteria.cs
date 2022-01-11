using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectsCriteria : ProjectsCriteriaDto
    {
        public string Code { get; set; }

        public string Description { get; set; }

        public Guid? CompanyId { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public bool IncludeDurationMonths { get; set; }

        public bool IncludeBudgets { get; set; }
    }
}
