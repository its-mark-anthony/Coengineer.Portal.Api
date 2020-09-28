using System;

namespace Coengineer.Portal.Models
{
    public class ProjectTaskDto : EntityBaseDto
    {
        public string Name { get; set; }

        public int DisplayOrder { get; set; }

        public Guid ProjectId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid? ParentTaskId { get; set; }
    }
}
