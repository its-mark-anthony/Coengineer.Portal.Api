using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementDto : EntityBaseDto
    {
        public string OrderNo { get; set; }

        public decimal Value { get; set; }

        public bool ApplyGst { get; set; }

        public Instant OrderDate { get; set; }

        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public DeliveryDto Delivery { get; set; }

        public VendorDto Vendor { get; set; }

        public decimal TotalAmount => 
            ProcurementItems?.Sum(details => details.Amount) ?? 0M;

        public decimal TaxPercent { get; set; }

        public decimal TotalGST => ApplyGst ?
            ((TaxPercent/100)*TotalAmount) : TotalAmount;

        public ICollection<ProcurementItemDto> ProcurementItems { get; set; }

        public ApprovalStatus Status { get; set; }

        public ApprovalProcessorDto ApprovalProcessor { get; set; }
    }
}
