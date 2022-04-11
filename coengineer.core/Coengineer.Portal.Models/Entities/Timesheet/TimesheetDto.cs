using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetDto : EntityApprovalBaseDto, IAuditableCreate
    {
        public Guid UserId { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public decimal BillableHours { get; set; }

        public decimal NonBillableHours { get; set; }

        public decimal TimeoffHours { get; set; }

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        [NotMapped]
        public List<TimeoffDto> Timeoffs {get;set;}

        public ICollection<TimesheetDailyDto> TimesheetDailies { get; set; }

        public decimal WorkHours => BillableHours + NonBillableHours;

        public decimal TotalHours => WorkHours + TimeoffHours;

        public bool HasApprovalPath { get; set; }
    }
}
