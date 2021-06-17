using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class JobSummaryDto
    {
        public Guid Id { get; set; }

        public JobType Type { get; set; }

        public object ReferenceObject { get; set; }
    }
}
