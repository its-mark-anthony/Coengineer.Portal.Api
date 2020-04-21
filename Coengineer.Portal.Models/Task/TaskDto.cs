using System;

namespace Coengineer.Portal.Models
{
    public class TaskDto : EntityBaseDto
    {
        public string TaskName { get; set; }

        public Guid ProjectId { get; set; }

        public Guid? ParentTaskId { get; set; }

        public bool IsLabel { get; set; }

        public ProjectDto Project { get; set; }

        public TaskDto Task { get; set; }
    }
}
