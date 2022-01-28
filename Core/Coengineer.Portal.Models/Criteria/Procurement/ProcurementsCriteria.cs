using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementsCriteria : ProcurementsCriteriaDto
    {
        public IEnumerable<Guid> EntityIds { get; set; }

        public bool IncludeDetails { get; set; }

    }
}
