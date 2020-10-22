using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectTaskUpdateDto
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public bool AllowTimeEntry { get; set; }

        public Instant StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public int DisplayOrder { get; set; }

        public int Level { get; set; }

        public Guid? ProjectId { get; set; }

        public Guid? ParentTaskId { get; set; }
    }
}
