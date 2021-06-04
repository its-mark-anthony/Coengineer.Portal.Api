using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangeDto
    {
        public IEnumerable<TimeoffDto> Timeoffs { get; set; }

        public JobSummaryDto JobSummary { get; set; }
    }
}
