using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffsCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? ApproverId { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Instant? MinimumDate { get; set; }

        public Instant? MaximumDate { get; set; }

        public Guid? NotId { get; set; }

        public string Comment { get; set; }

        public IEnumerable<TimeoffType> Types { get; set; }

        public IEnumerable<DayType> Ranges { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }


        public bool IncludeHistory { get; set; }

        public bool SortTimeoff { get; set; }

        public bool SortHistory { get; set; }
    }
}
