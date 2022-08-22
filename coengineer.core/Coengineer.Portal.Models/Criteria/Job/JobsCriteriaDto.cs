using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class JobsCriteriaDto : BaseFilterCriteria
    {
        public ICollection<JobStatus> Statuses { get; set; }

        public JobType? Type { get; set; }

        [JsonIgnore]
        public string Title { get; set; }

        [JsonIgnore]
        public string Description { get; set; }

        [JsonIgnore]
        public string Information { get; set; }

        [JsonIgnore]
        public Instant? StartDate { get; set; }

        [JsonIgnore]
        public Instant? EndDate { get; set; }

        [JsonIgnore]
        public Guid? CreatorId { get; set; }
    }
}
