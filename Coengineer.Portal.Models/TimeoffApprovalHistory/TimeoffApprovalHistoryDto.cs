using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffApprovalHistoryDto : EntityBaseDto
    {
        public Guid? ApproverId { get; set; }

        public Guid TimeoffId { get; set; }

        public int Status { get; set; }

        public LocalDateTime ApprovedOn { get; set; }

        public string Comment { get; set; }
    }
}
