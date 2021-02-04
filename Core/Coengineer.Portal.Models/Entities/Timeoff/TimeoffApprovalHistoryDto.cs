using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffApprovalHistoryDto : EntityBaseDto, IHistoryDto
    {
        public Guid? ApproverId { get; set; }

        public Guid TimeoffId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant ApprovedOn { get; set; }

        public string Comment { get; set; }
    }
}
