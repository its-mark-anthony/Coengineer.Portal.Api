using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ClientPurchaseOrderCriteriaDto : EntityBaseCriteria
    {
        public string PurchaseOrderNo { get; set; }

        public string Description { get; set; }

        public IEnumerable<ActionStatus> Statuses { get; set; }
    }
}
