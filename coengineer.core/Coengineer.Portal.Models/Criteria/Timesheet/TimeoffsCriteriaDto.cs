using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffsCriteriaDto : BaseFilterCriteria
    {
        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<TimeoffType> Types { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public IEnumerable<DayType> Ranges { get; set; }

        public bool ShowAllByTenant { get; set; }
    }
}
