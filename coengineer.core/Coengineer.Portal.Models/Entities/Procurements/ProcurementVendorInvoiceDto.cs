using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementVendorInvoiceDto : EntityBaseDto
    {
        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public string Content { get; set; }

        public string ContentType => FileUtility.GetMimeType(FileName);

        public string SavedFileName { get; set; }

        public Guid ProcurementId { get; set; }
    }
}
