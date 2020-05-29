using System;

namespace Coengineer.Portal.Models
{
    public class TaskSimpleDto
    {
        public Guid Id { get; set; }
        
        public string Name { get; set; }

        public Guid ProjectId { get; set; }

        public Guid DepartmentId { get; set; }
    }
}
