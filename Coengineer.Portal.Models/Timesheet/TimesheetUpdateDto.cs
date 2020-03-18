using System;
using System.Collections.Generic;
using System.Text;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetUpdateDto : EntityBaseDto
    {
        public int Status { get; set; }
        public int ApprovedBy { get; set; }
        public LocalDateTime DateFrom { get; set; }
        public LocalDateTime DateTo { get; set; }
    }
}
