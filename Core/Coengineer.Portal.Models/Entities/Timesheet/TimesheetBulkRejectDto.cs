using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetBulkRejectDto : TimesheetStatusUpdateDto
    {
        public IEnumerable<BulkStatusChangeDto> TimesheetRejects { get; set; }

        public Guid ApproverId { get; set; }
    }
}
