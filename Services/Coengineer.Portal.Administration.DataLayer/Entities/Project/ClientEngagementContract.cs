using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ClientEngagementContract : DbEntityIdBase
    {
        public Guid ClientEngagementId { get; set; }

        public string ReferenceNo { get; set; }

        public string Description { get; set; }

        public Instant ContractDate { get; set; }

        public Instant? CompletionDate { get; set; }

        public ActionStatus Status { get; set; }

        public ContractRetentionType RetentionType { get; set; }

        public ConfirmationStatus LiquidatedDamages { get; set; }

        public virtual ClientEngagement ClientEngagement { get; set; }
    }
}
