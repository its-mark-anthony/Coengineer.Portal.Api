using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntriesCriteria : EntityBaseCriteria
    {
        public IEnumerable<Guid> TaskIds { get; set; }


        public bool SortEntries { get; set; }
    }
}
