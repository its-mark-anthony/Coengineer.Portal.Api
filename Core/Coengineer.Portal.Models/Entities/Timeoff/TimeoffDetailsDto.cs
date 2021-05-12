using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Coengineer.Portal.Models
{
    public class TimeoffDetailsDto : TimeoffDto
    {
        public Guid? PendingApproverUserId { get; set; }
        
        public string PendingApproverName { get; set; }

        public IEnumerable<ApprovalHistoryDto> ApprovalHistories { get; set; }

        public JobSummaryDto JobSummary { get; set; }

        [NotMapped]
        public bool IsForFinalApprove { get; set; }
    }
}
