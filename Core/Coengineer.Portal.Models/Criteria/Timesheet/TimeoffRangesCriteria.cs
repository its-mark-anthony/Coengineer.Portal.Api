using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangesCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TimeoffIds { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public bool IncludeTimeoffs { get; set; }
    }
}
