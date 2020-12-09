using System;
using System.Collections.Generic;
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

        public decimal? TotalHours { get; set; }

        public IEnumerable<Guid> UserNames { get; set; }

        public IEnumerable<Guid> ProjectNames { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
