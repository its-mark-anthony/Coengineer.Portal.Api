using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangesCriteria : TimeoffRangesCriteriaDto
    {
        public Guid? UserId { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TimeoffIds { get; set; }

        public bool IncludeTimeoffs { get; set; }
    }
}
