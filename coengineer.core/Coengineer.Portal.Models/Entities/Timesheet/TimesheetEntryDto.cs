using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntryDto : EntityBaseDto
    {
        public LocalTime? TimeIn { get; set; }

        public LocalTime? TimeOut { get; set; }

        public BillingType BillingType { get; set; }

        public Guid? TaskId { get; set; }

        public string Comment { get; set; }

        public decimal Hours => NodatimeUtility.GetHoursDuration(TimeIn, TimeOut);
    }
}
