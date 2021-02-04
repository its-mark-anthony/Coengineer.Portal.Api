using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetsCriteria : EntityBaseCriteria
    {
        public string UserName { get; set; }

        public Guid? UserId { get; set; }

        public Guid? ApproverId { get; set; }

        public Instant? DateEntry { get; set; }

        public Instant? WeekStartEntry { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        // Includes
        public bool IncludeHistory { get; set; }

        public bool IncludeDaily { get; set; }

        public bool IncludeEntry { get; set; }

        // Sorts
        public bool SortHistory { get; set; }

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

        public void IncludeSortHistory(bool include, bool sort)
        {
            IncludeHistory = include;
            SortHistory = sort;
        }
    }
}
