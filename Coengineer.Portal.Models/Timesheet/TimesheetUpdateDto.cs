using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetUpdateDto
    {
        public TimesheetStatusCode Status { get; set; }

        public Guid UserId { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public LocalDateTime DateFrom { get; set; }

        public LocalDateTime DateTo { get; set; }

        public IEnumerable<TimesheetDailyUpdateDto> TimesheetDailies { get; set; }
    }
}
