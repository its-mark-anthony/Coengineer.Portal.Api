using System;

namespace Coengineer.Portal.Models
{
    public class TaskUpdateDto
    {
        public string TaskName { get; set; }

        public Guid ProjectId { get; set; }

        public Guid? ParentTaskId { get; set; }

        public bool IsLabel { get; set; }
    }
}
