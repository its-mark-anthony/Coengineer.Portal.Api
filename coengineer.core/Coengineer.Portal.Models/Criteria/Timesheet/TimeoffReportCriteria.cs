using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffReportCriteria : EntityBaseCriteria
    {
        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<TimeoffType> Types { get; set; }

        public IEnumerable<DayType> Ranges { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
