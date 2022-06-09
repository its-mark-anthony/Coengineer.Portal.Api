using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementUpdateDto : JobReferenceDto
    {
        public bool IsApplyGst { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant OrderDate { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public DeliverySaveDto Delivery { get; set; }

        public VendorSaveDto Vendor { get; set; }

        public IEnumerable<ProcurementLineItemSaveDto> ProcurementLineItems { get; set; }
    }
}
