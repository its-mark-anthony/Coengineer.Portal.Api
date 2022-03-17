using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetOverduesCriteria : TimesheetOverduesCriteriaDto
    {
        public int OverdueOffset { get; set; } = 0;

        public IEnumerable<Guid> Ids { get; set; }

        public IEnumerable<Guid> TimeoffIds { get; set; }
    }
}
