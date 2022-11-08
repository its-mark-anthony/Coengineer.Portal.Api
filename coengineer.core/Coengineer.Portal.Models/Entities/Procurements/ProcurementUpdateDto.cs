using System.Collections.Generic;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementUpdateDto : JobReferenceDto
    {
        public bool? IsApplyGst { get; set; }

        public Instant OrderDate { get; set; }

        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public DeliverySaveDto Delivery { get; set; }

        public VendorSaveDto Vendor { get; set; }

        public IEnumerable<ProcurementLineItemSaveDto> LineItems { get; set; }
    }
}
