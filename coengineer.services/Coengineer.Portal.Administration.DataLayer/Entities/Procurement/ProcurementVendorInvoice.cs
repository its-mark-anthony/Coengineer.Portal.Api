using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProcurementVendorInvoice : DbEntityBase
    {
        public Guid ProcurementId {  get; set; }

        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public string SavedFileName { get; set; }

        public virtual Procurement Procurement { get; set; }
    }
}
