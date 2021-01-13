using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetReportDto : UserReportDto
    {
        public Guid? UserId { get; set; }

        public LocalTime? TimeIn { get; set; }

        public LocalTime? TimeOut { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Instant? DateEntry { get; set; }

        public decimal? TotalHours { get; set; }

        public string Comment { get; set; }

        public IEnumerable<Guid> UserNames { get; set; }

        public IEnumerable<Guid> ProjectNames { get; set; }

        public IEnumerable<Guid> TaskNames { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
