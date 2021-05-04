using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimesheetSaveDto : JobReferenceDto
    {
        public Guid? Id { get; set; }

        [PropertyObject]
        public IEnumerable<TimesheetSaveDailyDto> TimesheetDailies { get; set; }
    }
}
