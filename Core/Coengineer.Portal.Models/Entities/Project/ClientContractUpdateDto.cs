using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ClientContractUpdateDto
    {
        public string Description { get; set; }

        public Instant? CompletionDate { get; set; }

        [PropertyRequired]
        public ActionStatus Status { get; set; }

        [PropertyRequired]
        public ContractRetentionType RetentionType { get; set; }

        public ConfirmationStatus LiquidatedDamages { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}
