using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDto : EntityBaseDto
    {
        public Guid ReferenceId { get; set; }

        public ApprovalStatus Status { get; set; }

        public LocalDateTime DateFrom { get; set; }

        public LocalDateTime DateTo { get; set; }
    }
}
