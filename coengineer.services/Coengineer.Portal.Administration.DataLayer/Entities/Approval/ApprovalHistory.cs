using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid? ApproverId { get; set; }

        public Guid? EntityReferenceId { get; set; }

        public Guid EntityId { get; set; }

        public ApprovalStatus EntityStatus { get; set; }

        public ApprovalAction ActionStatus { get; set; }

        public string Comment { get; set; }

        public EntityType TargetEntityType { get; set; }

        public int BatchNumber { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public Instant CreatedOn { get; set; }

        public string NextApprover { get; set; }

        public Guid? NextApproverId { get; set; }

        public virtual User User { get; set; }

        public virtual Approver Approver { get; set; }
    }
}
