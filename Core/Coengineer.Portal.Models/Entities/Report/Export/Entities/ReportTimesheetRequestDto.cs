using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTimesheetRequestDto
    {
        public InstantRange DateRange { get; set; }

        public ICollection<Guid> UserIds { get; set; }

        public ICollection<Guid> ProjectIds { get; set; }
    }
}
