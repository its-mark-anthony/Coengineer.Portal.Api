using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffReportResponseDto : UserReportResponseDto
    {
        public Guid? UserId { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Instant? DateEntry { get; set; }

        public decimal? DurationInHours { get; set; }

        public string Comment { get; set; }

        public string UserName { get; set; }

        public TimeoffType? Type { get; set; }

        public DayType? Range { get; set; }

        public ApprovalStatus? Status { get; set; }
    }
}
