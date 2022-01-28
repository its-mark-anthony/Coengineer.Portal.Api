using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementCreateDto : ProcurementUpdateDto
    {
        public DeliveryDto Delivery { get; set; }

        public VendorDto Vendor{ get; set; }

        public ICollection<ProcurementDetailDto> ProcurementDetails { get; set; }
    }
}
