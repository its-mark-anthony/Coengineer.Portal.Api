using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ClientContractCreateDto
    {
        [PropertyRequired]
        public string ReferenceNo { get; set; }

        public string Description { get; set; }

        [PropertyRequired]
        public Instant? ContractDate { get; set; }

        public Instant? CompletionDate { get; set; }

        [PropertyRequired]
        public ActionStatus Status { get; set; }

        [PropertyRequired]
        public ContractRetentionType RetentionType { get; set; }

        public ConfirmationStatus LiquidatedDamages { get; set; }
    }
}
