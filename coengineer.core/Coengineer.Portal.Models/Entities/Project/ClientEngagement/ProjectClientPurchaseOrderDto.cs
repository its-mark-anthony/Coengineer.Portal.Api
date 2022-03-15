using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderDto : EntityBaseDto
    {
        public Guid ClientEngagementId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string Description { get; set; }

        public Instant OrderDate { get; set; }

        public Instant? DueDate { get; set; }

        public decimal OrderValue { get; set; }

        public ActionStatus Status { get; set; }

        public ICollection<AttachmentDto> Attachments { get; set; }

        public int AttachmentCount => Attachments?.Count ?? 0;
    }
}
