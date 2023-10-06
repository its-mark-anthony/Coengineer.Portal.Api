using System;
using System.Collections.Generic;
using System.ComponentModel;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTimesheetRequestDto
    {
        [DisplayName("Date Entry")]
        public InstantRange DateRange { get; set; }

        [DisplayName("Users")]
        public ICollection<Guid> UserIds { get; set; }

        [DisplayName("Projects")]
        public ICollection<Guid> ProjectIds { get; set; }

        [DisplayName("Task Ids")]
        public ICollection<Guid> TaskIds { get; set; }
    }
}
