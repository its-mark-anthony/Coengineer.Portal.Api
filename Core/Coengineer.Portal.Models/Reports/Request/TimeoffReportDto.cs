using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffReportDto : UserReportDto
    {
        public Guid? UserId { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Instant? DateEntry { get; set; }

        public decimal? DurationInHours { get; set; }

        public string Comment { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> UserNames { get; set; }

        public IEnumerable<TimeoffType> Types { get; set; }

        public IEnumerable<DayType> Ranges { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
