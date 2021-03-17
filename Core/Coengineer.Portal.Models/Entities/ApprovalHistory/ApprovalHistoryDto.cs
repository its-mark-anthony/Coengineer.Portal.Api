using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoryDto : EntityBaseDto, IAuditableCreate
    {
        public Guid? ApproverId { get; set; }

        public Guid EntityId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant ApprovedOn { get; set; }

        public string Comment { get; set; }

        public ModuleCode ModuleCode { get; set; }


        public Instant CreatedOn { get;set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
