using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Accounting.DataLayer
{
    public class ProcurementDetail : DbEntityBase
    {
        public Guid ProcurementId { get; set; }

        public Guid BudgetId { get; set; }

        public string Description { get; set; }

        public string AccountAllocation { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public int Status { get; set; }

        public virtual Procurement Procurement { get; set; }
    }
}
