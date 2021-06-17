using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    [Obsolete("Looks like you dont need this anymore, ")]
    public class TimesheetEntriesCriteria : EntityBaseCriteria
    {
        public IEnumerable<Guid> TaskIds { get; set; }


        public bool SortEntries { get; set; }
    }
}
