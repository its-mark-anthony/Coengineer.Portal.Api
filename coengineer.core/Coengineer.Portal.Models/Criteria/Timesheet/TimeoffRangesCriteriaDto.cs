using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangesCriteriaDto : BaseFilterCriteria
    {
        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public IEnumerable<DayType> Ranges { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public IEnumerable<TimeoffType> Types { get; set; }

        public Guid? UserId { get; set; }

        public bool ShowAllByTenant { get; set; }
    }
}
