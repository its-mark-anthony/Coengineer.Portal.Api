using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetApprovalHistoryDto : EntityBaseDto
    {
        public Guid? ApproverId { get; set; }

        public Guid TimesheetId { get; set; }

        public TimesheetStatusCode Status { get; set; }

        public LocalDateTime ApprovedOn { get; set; }

        public string Comment { get; set; }
    }
}
