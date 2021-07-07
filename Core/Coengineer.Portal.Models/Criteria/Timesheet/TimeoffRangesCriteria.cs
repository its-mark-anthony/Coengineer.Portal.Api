using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangesCriteria : EntityBaseCriteria
    {
        public IEnumerable<Guid> TimeoffIds { get; set; }
    }
}
