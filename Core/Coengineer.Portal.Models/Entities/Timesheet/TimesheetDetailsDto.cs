using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Coengineer.Portal.Models
{
    public class TimesheetDetailsDto : TimesheetDto
    {
        public Guid? PendingApproverUserId { get; set; }

        public string PendingApproverName { get; set; }

        public IEnumerable<TimesheetDailyDto> TimesheetDailies { get; set; }

        public JobSummaryDto JobSummary { get; set; }

        [NotMapped]
        public bool IsForFinalApprove { get; set; }
    }
}
