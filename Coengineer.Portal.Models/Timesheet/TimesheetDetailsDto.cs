using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDetailsDto : TimesheetDto
    {
        public TimesheetStatusCode Status { get; set; }

        public IEnumerable<string> ApprovedBy { get; set; }

        public LocalDateTime DateFrom { get; set; }

        public LocalDateTime DateTo { get; set; }
    }
}
