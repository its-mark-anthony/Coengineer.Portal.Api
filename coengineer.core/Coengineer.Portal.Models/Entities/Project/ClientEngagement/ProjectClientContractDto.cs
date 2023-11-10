using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractDto : EntityBaseDto
    {
        public Guid ClientEngagementId { get; set; }

        public string ReferenceNo { get; set; }

        public string Description { get; set; }

        public decimal ContractValue { get; set; }

        public Instant ContractDate { get; set; }

        public Instant? CompletionDate { get; set; }

        public ActionStatus Status { get; set; }

        public ContractRetentionType RetentionType { get; set; }

        public ConfirmationStatus LiquidatedDamages { get; set; }

        public ICollection<AttachmentDto> Attachments { get; set; }

        public int AttachmentCount => Attachments?.Count ?? 0;
    }
}
