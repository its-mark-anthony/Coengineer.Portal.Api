using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
