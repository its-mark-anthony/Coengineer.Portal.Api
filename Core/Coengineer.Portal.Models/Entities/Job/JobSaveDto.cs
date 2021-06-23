using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobSaveDto
    {
        public Guid? Id { get; set; }

        public Guid? ResourceId { get; set; }

        public object ResourceObject { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Information { get; set; }

        public JobType Type { get; set; }

        public JobStatus Status { get; set; }

        public object ReferenceObject { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public List<JobTaskSaveDto> Tasks { get; set; }

        public Guid? CompanyId { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
