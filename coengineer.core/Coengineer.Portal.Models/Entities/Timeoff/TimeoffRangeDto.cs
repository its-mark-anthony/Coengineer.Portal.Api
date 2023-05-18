using System;
using System.Collections.Generic;
using System.Linq;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangeDto : EntityApprovalBaseDto, IJobSummaryEntity, IAttachmentEntity
    {
        public Guid UserId { get; set; }

        public string UserDisplayName { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public decimal DurationInHours => Timeoffs?.Sum(timeoff => timeoff.DurationInHours) ?? 0M;

        public string Reference { get; set; }

        public bool IncludeWeekend { get; set; }

        public IEnumerable<TimeoffDto> Timeoffs { get; set; }

        public JobSummaryDto JobSummary { get; set; }

        public ICollection<AttachmentDto> Attachments { get; set; }
    }
}
