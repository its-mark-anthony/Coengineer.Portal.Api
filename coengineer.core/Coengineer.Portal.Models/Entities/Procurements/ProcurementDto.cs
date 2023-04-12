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

        public decimal TaxPercent { get; set; }

        public ICollection<ProcurementLineItemDto> LineItems { get; set; }

        public decimal TotalAmount => TotalItemAmount + (IsApplyGst ? TotalGST : 0M);

        public decimal TotalGST => IsApplyGst ? ((TaxPercent/100) * TotalItemAmount) : TotalItemAmount;

        [JsonIgnore]
        public decimal TotalItemAmount => LineItems?.Sum(details => details.TotalAmount) ?? 0M;

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string ProjectCode { get; set; }
    }
}
