using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffApprovalQueueDto : TimeoffDto, IApprovalDto
    {
        public string UserFullName { get; set; }

        [NotMapped]
        public decimal TimeoffDuration { get; set; }

        public PendingApproverType PendingApprover { get; set; } = PendingApproverType.None;
    }
}
