using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderUpdateDto
    {
        public string PurchaseOrderNo { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        public Instant OrderDate { get; set; }

        [DefaultValue(null)]
        public Instant? DueDate { get; set; }

        [DefaultValue(null)]
        public decimal? OrderValue { get; set; }

        public ActionStatus Status { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}
