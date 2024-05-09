using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class InvoiceDto : EntityApprovalBaseDto
    {
        public ProjectDto Project { get; set; }

        public string OrderReference { get; set; }

        public string InvoiceNo { get; set; }

        public DateOnly? PaymentDate { get; set; }

        public string InvoiceTo { get; set; }

        public Guid? InvoiceToContactId { get; set; }

        public string Title { get; set; }

        public InvoiceStatus? Status { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public DateOnly? InvoiceDate { get; set; }

        public decimal TaxPercent { get; set; }

        public decimal? Retention { get; set; }

        public decimal? Forecast { get; set; }

        public decimal InvoiceAmount => LineItems?.Sum(details => details.Amount) ?? 0M;

        public decimal TotalAmount => InvoiceAmount - (Retention ?? 0M);

        public ICollection<InvoiceLineItemDto> LineItems { get; set; }

        public ContactDto Contact { get; set; }

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string ProjectCode { get; set; }

        public string CreatedBy { get; set; }

        public decimal TotalGSTAmount => (TaxPercent / 100) * InvoiceAmount;

        public decimal TotalAmountWithGST => InvoiceAmount + TotalGSTAmount;

        public InvoiceVendorDto Vendor { get; set; }

        public ICollection<AttachmentDto> Attachments { get; set; }

        public bool HasAttachments => !Attachments.IsNullOrEmpty();
    }
}