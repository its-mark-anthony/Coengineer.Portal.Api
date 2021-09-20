using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetsCriteria : TimesheetsCriteriaDto
    {
        public string UserName { get; set; }

        public Guid? UserId { get; set; }

        public Guid? ApproverId { get; set; }

        public Instant? DateEntry { get; set; }

        public Instant? WeekStartEntry { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public IEnumerable<Guid> TimeoffIds { get; set; }

        public bool IncludeEntry { get; set; }

        public bool SortEntries { get; set; }
    }
}
