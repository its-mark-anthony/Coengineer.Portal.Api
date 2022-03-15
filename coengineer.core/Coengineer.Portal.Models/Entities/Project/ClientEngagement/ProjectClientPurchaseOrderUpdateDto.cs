using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderUpdateDto
    {
        [PropertyRequired]
        public string PurchaseOrderNo { get; set; }

        public string Description { get; set; }

        [PropertyRequired]
        public Instant? OrderDate { get; set; }

        public Instant? DueDate { get; set; }

        public decimal? OrderValue { get; set; }

        [PropertyRequired]
        public ActionStatus Status { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}
