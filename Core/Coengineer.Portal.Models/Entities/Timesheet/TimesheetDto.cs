using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDto : EntityBaseDto, IAuditableCreate
    {
        public Guid UserId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public decimal TotalHours { get; set; }

        [NotMapped]
        public bool IsForFinalApprove { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
