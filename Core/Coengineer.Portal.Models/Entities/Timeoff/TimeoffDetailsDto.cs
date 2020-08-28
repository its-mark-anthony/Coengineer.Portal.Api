using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffDetailsDto : TimeoffDto
    {
        public IEnumerable<TimeoffApprovalHistoryDto> TimeoffApprovalHistories { get; set; }
    }
}
