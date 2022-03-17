using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class JobSummaryDto
    {
        public Guid JobId { get; set; }

        public JobType JobType { get; set; }

        public object ReferenceObject { get; set; }
    }
}
