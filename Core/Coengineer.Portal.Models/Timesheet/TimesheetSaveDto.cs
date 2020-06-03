using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetSaveDto
    {
        public Guid ReferenceId { get; set; }

        public IEnumerable<TimesheetSaveDailyDto> TimesheetDailies { get; set; }
    }
}
