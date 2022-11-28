using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectResourceSummaryDto
    {
        public Guid TaskId { get; set; }

        public string TaskName { get; set; }

        public ICollection<ProjectResourceDto> ProjectResources { get; set; }

    }

    public class ProjectResourceDto : EntityBaseDto
    {
        public Guid UserId { get; set; }

        public string FullName { get; set; }

        public string Title { get; set; }

        public string YearsOfExperience { get; set; }
    }
}
