using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntryDto : EntityBaseDto, IAuditableCreate
    {
        public LocalTime TimeIn { get; set; }

        public LocalTime TimeOut { get; set; }

        public BillingType BillingType { get; set; }

        public Guid? TaskId { get; set; }

        public string Comment { get; set; }

        public decimal Hours => NodatimeUtility.GetHoursDuration(TimeIn, TimeOut);

        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
