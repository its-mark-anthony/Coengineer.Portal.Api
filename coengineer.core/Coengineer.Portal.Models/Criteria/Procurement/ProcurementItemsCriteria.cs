using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementItemsCriteria : EntityBaseCriteria
    {
        public Guid? ProcurementId { get; set; }

        public IEnumerable<Guid> Ids { get; set; }
    }
}
