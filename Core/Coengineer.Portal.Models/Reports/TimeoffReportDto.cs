using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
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

        [ReportGroupKey]
        public TimeoffType? Type { get; set; }

        [ReportGroupKey]
        public DayType? Range { get; set; }

        public decimal? DurationInHours { get; set; }

        public ApprovalStatus? Status { get; set; }

        public string Comment { get; set; }

        public IEnumerable<Guid> UserName { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }
    }
}
