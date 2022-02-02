using System.Collections.Generic;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectTaskSaveDto
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public bool AllowTimeEntry { get; set; }

        public Instant StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public decimal EstimatedHours { get; set; }

        public decimal Cost { get; set; }

        public IEnumerable<ProjectTaskSaveDto> Tasks { get; set; }
    }
}
