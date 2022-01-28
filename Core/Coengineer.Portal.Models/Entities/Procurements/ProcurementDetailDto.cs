using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementDetailDto : EntityBaseDto
    {
        public Guid ProcurementId { get; set; }

        public Guid BudgetId { get; set; }

        public string Description { get; set; }

        public string AccountAllocation { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Amount => UnitPrice;

        public int Status { get; set; }
    }
}
