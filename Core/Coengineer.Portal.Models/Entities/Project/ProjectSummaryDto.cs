using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectSummaryDto : ProjectDto
    {
        public IEnumerable<ProjectTaskDto> AllTasks { get; set; }
    }
}
