using System;

namespace Coengineer.Portal.Models
{
    public class ProjectTasksCriteriaDto : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }
    }
}
