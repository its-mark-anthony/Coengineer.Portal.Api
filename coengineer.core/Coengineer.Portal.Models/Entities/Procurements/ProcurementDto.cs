using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class ProcurementDto : EntityApprovalBaseDto
    {
        public ProjectDto Project { get; set; }

        public string OrderNo { get; set; }

        public bool IsApplyGst { get; set; }

        public DateOnly OrderDate { get; set; }

        public DateOnly DeliveryDate { get; set; }

        public string Description { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public ProcurementVendorDto Vendor { get; set; }

        public ProcurementContactDto Contact { get; set; }

        public decimal TaxPercent { get; set; }

        public CurrencyDto Currency { get; set; }

        public UnitOfMeasurementType? UnitOfMeasurement { get; set; }

        public IEnumerable<Guid> RequestorUserIds { get; set; }

        public ICollection<ProcurementLineItemDto> LineItems { get; set; }

        public ICollection<AttachmentDto> Attachments { get; set; }

        public ProcurementStatus? ProcurementStatus { get; set; }

        public ICollection<ProcurementVendorInvoiceDto> VendorInvoices { get; set; }

        public ICollection<ProcurementDocketDto> Dockets { get; set; }

        public ICollection<ProcurementInvoiceDto> Invoices { get; set; }

        public bool HasAttachments => !Attachments.IsNullOrEmpty();

        public decimal TotalAmount => TotalItemAmount + (IsApplyGst ? TotalGST : 0M);

        public decimal TotalGST => IsApplyGst ? (TaxPercent / 100 * TotalItemAmount) : 0M;

        public decimal TotalItemAmount => LineItems?.Sum(details => details.TotalAmount) ?? 0M;

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string ProjectCode { get; set; }

        public string CreatedBy { get; set; }
    }
}
