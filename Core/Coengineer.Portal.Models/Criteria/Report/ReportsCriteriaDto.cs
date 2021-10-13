using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportsCriteriaDto : EntityBaseCriteria
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Owner { get; set; }

        public IEnumerable<EntityType> EntityTypes { get; set; }
    }
}
