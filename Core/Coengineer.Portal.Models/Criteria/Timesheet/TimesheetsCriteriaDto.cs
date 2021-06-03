using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetsCriteriaDto : EntityBaseCriteria
    {
        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
