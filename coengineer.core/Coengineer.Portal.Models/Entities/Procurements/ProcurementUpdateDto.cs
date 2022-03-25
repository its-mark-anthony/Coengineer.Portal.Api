using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementUpdateDto : JobReferenceDto
    {
        public bool IsApplyGst { get; set; }

        [PropertyRequired]
        public Instant OrderDate { get; set; }

        [PropertyRequired]
        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public DeliveryDto Delivery { get; set; }

        public VendorSaveDto Vendor { get; set; }

        public IEnumerable<ProcurementItemSaveDto> ProcurementItems { get; set; }
    }
}
