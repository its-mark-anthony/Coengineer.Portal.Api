using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectClientEngagementPurchaseOrder : DbEntityIdBase
    {
        public Guid ClientEngagementId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string Description { get; set; }

        public Instant OrderDate { get; set; }

        public Instant? DueDate { get; set; }

        public decimal OrderValue { get; set; }

        public ActionStatus Status { get; set; }

        public virtual ProjectClientEngagement ClientEngagement { get; set; }

        [NotMapped]
        public virtual ICollection<Attachment> Attachments { get; set; }
    }
}
