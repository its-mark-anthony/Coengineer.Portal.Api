using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractUpdateDto
    {
        public string ReferenceNo { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        public decimal ContractValue { get; set; }

        public Instant ContractDate { get; set; }

        [DefaultValue(null)]
        public Instant? CompletionDate { get; set; }

        public ActionStatus Status { get; set; }

        public ContractRetentionType RetentionType { get; set; }

        [DefaultValue(ConfirmationStatus.No)]
        public ConfirmationStatus LiquidatedDamages { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}
