using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetReportResponseDto : UserReportResponseDto
    {
        [ReportGroupKey]
        public Guid? UserId { get; set; }

        [ReportGroupKey]
        public Instant? DateFrom { get; set; }

        [ReportGroupKey]
        public Instant? DateTo { get; set; }

        public decimal? TotalHours { get; set; }

        public string UserName { get; set; }

        public string ProjectName { get; set; }

        public string TaskName { get; set; }

        public ApprovalStatus? Status { get; set; }
    }
}
