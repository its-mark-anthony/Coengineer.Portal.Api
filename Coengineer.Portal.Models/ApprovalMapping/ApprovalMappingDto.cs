using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalMappingDto : EntityBaseDto
    {
        public Guid ApproverId { get; set; }

        public Guid TimesheetId { get; set; }

        public LocalDateTime ApprovedOn { get; set; }

        public string Comment { get; set; }
    }
}
