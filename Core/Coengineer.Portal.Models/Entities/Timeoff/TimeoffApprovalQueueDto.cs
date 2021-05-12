using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffApprovalQueueDto : TimeoffDto, IApprovalDto, IApprovable
    {
        public string UserFullName { get; set; }

        [NotMapped]
        public decimal TimeoffDuration { get; set; }

        public PendingApproverType PendingApprover { get; set; } = PendingApproverType.None;

        public Guid? ProcessedByUserId { get; set; }

        public string ProcessedBy { get; set; }

        public Guid? NextApproverUserId { get; set; }

        public string NextApprover { get; set; }
    }
}
