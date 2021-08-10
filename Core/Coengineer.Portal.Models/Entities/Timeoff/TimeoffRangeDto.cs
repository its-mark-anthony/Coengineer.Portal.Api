using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangeDto : EntityBaseDto, IJobSummaryEntity
    {
        public Guid UserId { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public decimal DurationInHours { get; set; }

        public ApprovalStatus Status { get; set; }

        public ApprovalProcessorDto ApprovalProcessor { get; set; }

        public IEnumerable<TimeoffDto> Timeoffs { get; set; }

        public JobSummaryDto JobSummary { get; set; }
    }
}
