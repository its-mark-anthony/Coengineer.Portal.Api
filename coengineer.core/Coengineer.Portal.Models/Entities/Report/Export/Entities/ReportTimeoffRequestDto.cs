using System;
using System.Collections.Generic;
using System.ComponentModel;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTimeoffRequestDto
    {
        [DisplayName("Date Entry")]
        public InstantRange DateRange { get; set; }

        [DisplayName("Types")]
        public ICollection<TimeoffType> Types { get; set; }

        [DisplayName("Ranges")]
        public ICollection<DayType> DayTypes { get; set; }

        [DisplayName("Users")]
        public ICollection<Guid> UserIds { get; set; }

        [DisplayName("Approval Status")]
        public ICollection<ApprovalStatus> Statuses { get; set; }
    }
}
