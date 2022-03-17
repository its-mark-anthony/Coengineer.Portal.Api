using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractCriteria : ProjectClientContractCriteriaDto
    {
        public Guid? ProjectId { get; set; }

        public IEnumerable<Guid> ProjectIds { get; set; }
    }
}
