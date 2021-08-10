using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetSaveEntryDto
    {
        public Guid? Id { get; set; }

        [PropertyRequired]
        public LocalTime TimeIn { get; set; }

        [PropertyRequired]
        public LocalTime TimeOut { get; set; }

        [PropertyRequired]
        public Guid TaskId { get; set; }

        public BillingType BillingType { get; set; }

        public string Comment { get; set; }
    }
}
