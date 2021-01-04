using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetsCriteria : EntityBaseCriteria
    {
        public IEnumerable<Guid> TaskIds { get; set; }
    }
}
