using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoryDto : EntityBaseDto
    {
        public Guid? ApproverId { get; set; }

        public Guid EntityId { get; set; }

        public ApprovalStatus EntityStatus { get; set; }

        public ActionStatus ActionStatus { get; set; }

        public Instant ApprovedOn { get; set; }

        public string Comment { get; set; }

        public string CreatedBy { get; set; }

        public ModuleCode ModuleCode { get; set; }

        public int BatchNumber { get; set; }

        public Guid UserId { get; set; }
    }
}
