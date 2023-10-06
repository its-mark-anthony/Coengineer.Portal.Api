using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportGenerateTimesheetCriteriaDto : BaseFilterCriteria
    {
        public IEnumerable<Guid> ProjectIds { get; set; }
        public Instant? DateFrom { get; set; }
        public Instant? DateTo { get; set; }
        public IEnumerable<ApprovalStatus> Statuses { get; set; }
        public IEnumerable<Guid> UserIds { get; set; }
        public IEnumerable<Guid> TaskIds { get; set; }
    }
}
