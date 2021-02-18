using System;
using System.Collections.Generic;
using System.Text;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoryCreateDto
    {
        public Guid? ApproverId { get; set; }

        public Guid EntityId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant ApprovedOn { get; set; }

        public string Comment { get; set; }

        public ModuleCode ModuleCode { get; set; }
    }
}
