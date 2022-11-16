using Coengineer.Portal.Shared;
using NodaTime;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangeSaveDto
    {
        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public string Comment { get; set; }

        public bool includeWeekend { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}
