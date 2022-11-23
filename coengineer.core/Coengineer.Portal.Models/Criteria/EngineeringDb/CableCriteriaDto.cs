using System;

namespace Coengineer.Portal.Models
{
    public class CableCriteriaDto : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public string CableNo { get; set; }

        public string CableId { get; set; }
    }
}