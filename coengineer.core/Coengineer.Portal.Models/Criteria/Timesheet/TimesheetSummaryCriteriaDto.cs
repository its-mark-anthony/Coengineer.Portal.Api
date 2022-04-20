using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetSummaryCriteriaDto : BaseFilterCriteria
    {
        public Instant? Date { get; set; }

        public string UserName { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public bool ShowAllUsers { get; set; }
    }
}
