using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class InvoiceStatusHistory : DbEntityBase
    {
        public Guid InvoiceId { get; set; }

        public InvoiceStatus Status { get; set; }

        public CreationType Type { get; set; }

        public string Remarks { get; set; }

        public virtual Invoice Invoice { get; set; }
    }
}
