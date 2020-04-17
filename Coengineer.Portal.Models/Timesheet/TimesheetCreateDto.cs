using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetCreateDto : EntityBaseDto
    {
        public TimesheetStatusCode Status { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public LocalDateTime DateFrom { get; set; }

        public LocalDateTime DateTo { get; set; }
    }
}
