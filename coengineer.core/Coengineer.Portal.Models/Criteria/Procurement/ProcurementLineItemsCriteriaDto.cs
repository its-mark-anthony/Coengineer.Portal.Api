using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementLineItemsCriteriaDto : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
