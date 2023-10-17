using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetsCriteriaDto : BaseFilterCriteria
    {
        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public Guid? UserId { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public bool ShowAllByTenant { get; set; }
    }
}