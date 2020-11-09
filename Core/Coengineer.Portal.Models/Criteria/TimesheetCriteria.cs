using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetCriteria : EntityBaseCriteria
    {
        public IEnumerable<Guid> TaskId { get; set; }
    }
}
