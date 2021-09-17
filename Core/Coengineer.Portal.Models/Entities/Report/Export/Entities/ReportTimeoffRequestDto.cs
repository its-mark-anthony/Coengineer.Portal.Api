using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTimeoffRequestDto
    {
        public InstantRange DateRange { get; set; }

        public ICollection<TimeoffType> Types { get; set; }

        public ICollection<DayType> DayTypes { get; set; }

        public ICollection<Guid> UserIds { get; set; }
    }
}
