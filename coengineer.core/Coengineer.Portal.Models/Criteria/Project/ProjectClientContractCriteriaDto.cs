using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractCriteriaDto :  BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public IEnumerable<Guid> ProjectIds { get; set; }

        public string ReferenceNo { get; set; }

        public string Description { get; set; }

        public IEnumerable<ActionStatus> Statuses { get; set; }
    }
}
