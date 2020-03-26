using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetUpdateDto : EntityBaseDto
    {
        public TimesheetStatusCode Status { get; set; }

        public Guid ApprovedBy { get; set; }

        public LocalDateTime DateFrom { get; set; }

        public LocalDateTime DateTo { get; set; }
    }
}
