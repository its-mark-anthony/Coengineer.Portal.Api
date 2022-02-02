using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectTaskSaveListDto
    {
        public IEnumerable<ProjectTaskSaveDto> Tasks { get; set; }
    }
}
