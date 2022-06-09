using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementDto : EntityApprovalBaseDto
    {
        public string OrderNo { get; set; }

        public bool IsApplyGst { get; set; }

        public Instant OrderDate { get; set; }

        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public DeliveryDto Delivery { get; set; }

        public VendorDto Vendor { get; set; }

        public decimal TotalAmount => TotalItemAmount +
            (IsApplyGst ? TotalGST : 0M);

        public decimal TaxPercent { get; set; }

        public decimal TotalGST => IsApplyGst ?
            ((TaxPercent/100) * TotalItemAmount) : TotalItemAmount;

        [JsonIgnore]
        public decimal TotalItemAmount =>
        ProcurementLineItems?.Sum(details => details.Amount) ?? 0M;

        public ICollection<ProcurementLineItemDto> ProcurementLineItems { get; set; }
    }
}
