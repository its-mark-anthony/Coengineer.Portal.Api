using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractCriteriaDto :  EntityBaseCriteria
    {
        public string ReferenceNo { get; set; }

        public string Description { get; set; }

        public IEnumerable<ActionStatus> Statuses { get; set; }
    }
}
