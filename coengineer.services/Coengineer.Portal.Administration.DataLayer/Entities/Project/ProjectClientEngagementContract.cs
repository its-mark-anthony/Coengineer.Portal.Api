using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectClientEngagementContract : DbEntityIdBase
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

        public virtual ProjectClientEngagement ClientEngagement { get; set; }

        [NotMapped]
        public virtual ICollection<Attachment> Attachments { get; set; }
    }
}
