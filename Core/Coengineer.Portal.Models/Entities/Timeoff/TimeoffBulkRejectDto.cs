using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimeoffBulkRejectDto : TimeoffStatusUpdateDto
    {
        public IEnumerable<BulkStatusChangeDto> TimeoffRejects { get; set; }

        public Guid ApproverId { get; set; }
    }
}
