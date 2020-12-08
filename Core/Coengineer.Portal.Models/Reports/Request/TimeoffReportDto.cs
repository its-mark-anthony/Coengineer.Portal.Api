using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffReportDto : UserReportDto
    {
        [ReportGroupKey]
        public Guid? UserId { get; set; }

        [ReportGroupKey]
        public Instant? DateFrom { get; set; }

        [ReportGroupKey]
        public Instant? DateTo { get; set; }

        public decimal? DurationInHours { get; set; }

        public string Comment { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> UserNames { get; set; }

        public IEnumerable<TimeoffType> Types { get; set; }

        public IEnumerable<DayType> Ranges { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
