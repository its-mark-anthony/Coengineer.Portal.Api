using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDto : EntityBaseDto
    {
        public Guid ReferenceId { get; set; }

        public Guid UserId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }
    }
}
