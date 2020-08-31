using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffApprovalQueueDto : TimeoffDto
    {
        public string UserFullName { get; set; }

        public PendingApproverType PendingApprover { get; set; } = PendingApproverType.None;

        public int ApprovalSequenceNumber { get; set; }
    }
}
