using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetsCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }
    }
}
