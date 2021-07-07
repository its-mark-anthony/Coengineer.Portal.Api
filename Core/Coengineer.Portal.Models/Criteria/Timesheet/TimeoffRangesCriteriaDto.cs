using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangesCriteriaDto : EntityBaseCriteria
    {
        public IEnumerable<Guid> TimeoffIds { get; set; }
    }
}
