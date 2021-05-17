using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetBulkApproveDto : TimesheetStatusUpdateDto
    {
        public IEnumerable<BulkStatusChangeDto> TimesheetApproves { get; set; }

        public Guid ApproverId { get; set; }
    }
}
