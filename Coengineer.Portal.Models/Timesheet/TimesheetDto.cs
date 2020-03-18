using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDto : EntityBaseDto
    {
        public int Status { get; set; }
        public int ApprovedBy { get; set; }
        public LocalDateTime DateFrom { get; set; }
        public LocalDateTime DateTo { get; set; }
    }
}
