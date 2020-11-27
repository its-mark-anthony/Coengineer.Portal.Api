using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDto : EntityBaseDto, IApprovable
    {
        public Guid UserId { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public decimal TotalHours { get; set; }
    
        public string ApproverName { get; set; }
    }
}
