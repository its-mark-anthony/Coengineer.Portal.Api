using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class JobsCriteriaDto : EntityBaseCriteria
    {
        public ICollection<JobStatus> Statuses { get; set; }

        public JobType? Type { get; set; }
    }
}
