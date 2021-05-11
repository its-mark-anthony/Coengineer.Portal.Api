using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetsCriteria : EntityBaseCriteria
    {
        public bool IsOverdue { get; set; }

        public string UserName { get; set; }

        public Guid? UserId { get; set; }

        public Guid? ApproverId { get; set; }

        public Instant? DateEntry { get; set; }

        public Instant? WeekStartEntry { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public IEnumerable<Guid> TimeoffIds { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }


        // Includes
        public bool IncludeDaily { get; set; }

        public bool IncludeEntry { get; set; }

        // Sorts
        public bool SortTimesheet { get; set; }

        public bool SortDaily { get; set; }

        public bool SortEntry { get; set; }

        public void IncludeSortChildren(bool include, bool sort)
        {
            IncludeDaily = include;
            IncludeEntry = include;
            SortDaily = sort;
            SortEntry = sort;
        }
    }
}
