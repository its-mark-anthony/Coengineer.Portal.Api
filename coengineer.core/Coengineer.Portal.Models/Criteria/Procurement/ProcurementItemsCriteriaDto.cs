using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementItemsCriteriaDto : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
