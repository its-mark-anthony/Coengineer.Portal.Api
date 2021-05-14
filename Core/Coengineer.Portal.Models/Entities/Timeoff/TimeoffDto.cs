using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffDto : EntityBaseDto, IAuditableCreate, IAutditableUpdate
    {
        public Guid UserId { get; set; }

        public ApprovalStatus Status { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public Instant? DateEntry { get; set; }

        public string Comment { get; set; }

        public decimal DurationInHours { get; set; }

        [NotMapped]
        public bool IsForFinalApprove { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public Instant? UpdatedOn { get; set; }

        public Guid? UpdaterId { get; set; }

        public string UpdatedBy { get; set; }
    }
}
