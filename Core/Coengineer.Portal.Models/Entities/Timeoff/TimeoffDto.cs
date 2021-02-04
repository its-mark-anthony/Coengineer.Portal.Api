using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffDto : EntityBaseDto, IApprovable
    {
        public Guid UserId { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public ApprovalStatus Status { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public string Comment { get; set; }

        public decimal DurationInHours { get; set; }

        public Guid? ProcessedById { get; set; }

        public string ProcessedBy { get; set; }

        public Guid? NextApproverId { get; set; }

        public string NextApprover { get; set; }
    }
}
