using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetReportDto : UserReportDto
    {
        [ReportGroupKey]
        public Guid? UserId { get; set; }

        [ReportGroupKey]
        public Instant? DateFrom { get; set; }

        [ReportGroupKey]
        public Instant? DateTo { get; set; }

        public ApprovalStatus? Status { get; set; }

        public decimal? TotalHours { get; set; }

        public IEnumerable<Guid> UserName { get; set; }
        public IEnumerable<Guid> ProjectName { get; set; }
        public IEnumerable<Guid> UserIds { get; set; }
        public IEnumerable<Guid> TaskIds { get; set; }
    }
}
