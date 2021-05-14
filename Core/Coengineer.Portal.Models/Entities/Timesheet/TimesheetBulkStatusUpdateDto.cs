using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetBulkStatusUpdateDto : TimesheetStatusUpdateDto
    {
        public IEnumerable<Guid> Ids { get; set; }
    }
}
