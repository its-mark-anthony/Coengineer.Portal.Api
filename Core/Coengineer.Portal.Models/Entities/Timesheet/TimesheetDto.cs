using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDto : EntityBaseDto, IAuditableCreate
    {
        public Guid UserId { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public decimal TotalHours { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
