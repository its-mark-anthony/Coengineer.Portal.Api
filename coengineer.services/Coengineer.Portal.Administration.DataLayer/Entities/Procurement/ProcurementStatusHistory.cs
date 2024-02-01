using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProcurementStatusHistory : DbEntityBase
    {
        public Guid ProcurementId { get; set; }

        public ProcurementStatus Status { get; set; }

        public CreationType Type { get; set; }

        public string Remarks { get; set; }

        public virtual Procurement Procurement { get; set; }
    }
}
