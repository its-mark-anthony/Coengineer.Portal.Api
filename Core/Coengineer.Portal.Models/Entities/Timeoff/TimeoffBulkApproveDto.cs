using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffBulkApproveDto : TimeoffStatusUpdateDto
    {
        public IEnumerable<BulkStatusChangeDto> TimeoffApproves { get; set; }

        public Guid ApproverId { get; set; }
    }
}
