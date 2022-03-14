using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetReportResponseDto : UserReportResponseDto
    {
        public Guid? UserId { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Instant? DateEntry { get; set; }

        // TODO(apascual): The reason why this one is not get is because the
        // ReportBuilder.BuildReportEntity does not support setting value when readonly
        // Consider improving this later on
        public decimal? TotalHours { get; set; }

        public decimal? BillableHours { get; set; }

        public decimal? NonBillableHours { get; set; }

        public decimal? TimeoffHours { get; set; }

        public string UserName { get; set; }

        public string ProjectName { get; set; }

        public string TaskName { get; set; }

        public ApprovalStatus? Status { get; set; }

        public string Comment { get; set; }

        public LocalTime? TimeIn { get; set; }

        public LocalTime? TimeOut { get; set; }

        public Guid? TaskId { get; set; }
    }
}
