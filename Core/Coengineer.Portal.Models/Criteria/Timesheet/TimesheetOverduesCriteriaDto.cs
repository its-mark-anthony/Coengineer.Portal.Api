using NodaTime;
using System;

namespace Coengineer.Portal.Models
{
    public class TimesheetOverduesCriteriaDto : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Instant? WeekStartEntry { get; set; }
    }
}
