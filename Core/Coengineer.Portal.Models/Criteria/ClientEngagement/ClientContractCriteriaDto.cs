using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ClientContractCriteriaDto :  EntityBaseCriteria
    {
        public string ReferenceNo { get; set; }

        public string Description { get; set; }

        public IEnumerable<ActionStatus> Statuses { get; set; }
    }
}
