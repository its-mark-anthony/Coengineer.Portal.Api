using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffReportResponseDto : UserReportResponseDto
    {
        [ReportGroupKey]
        public Guid? UserId { get; set; }

        [ReportGroupKey]
        public Instant? DateFrom { get; set; }

        [ReportGroupKey]
        public Instant? DateTo { get; set; }

        public decimal? DurationInHours { get; set; }

        public string Comment { get; set; }

        public Guid? UserName { get; set; }

        public TimeoffType? Type { get; set; }

        public DayType? Range { get; set; }

        public ApprovalStatus? Status { get; set; }
    }
}
