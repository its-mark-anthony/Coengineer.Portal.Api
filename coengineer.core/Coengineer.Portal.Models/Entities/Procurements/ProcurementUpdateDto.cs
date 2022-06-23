using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementUpdateDto : JobReferenceDto
    {
        public bool? IsApplyGst { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant OrderDate { get; set; }

        [Required(ErrorMessage = "Cannot be blank.")]
        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        [Required(ErrorMessage = "Delivery details is required.")]
        public DeliverySaveDto Delivery { get; set; }

        [Required(ErrorMessage = "Vendor details is required.")]
        public VendorSaveDto Vendor { get; set; }

        public IEnumerable<ProcurementLineItemSaveDto> LineItems { get; set; }
    }
}
