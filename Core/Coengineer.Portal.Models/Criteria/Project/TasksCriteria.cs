using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TasksCriteria : TasksCriteriaDto
    {
        public Guid? ProjectId { get; set; }

        public IEnumerable<Guid> ProjectIds { get; set; }

        // TODO (Elliot --- Check if used)
        //public bool IncludeActualHours { get; set; }
    }
}
