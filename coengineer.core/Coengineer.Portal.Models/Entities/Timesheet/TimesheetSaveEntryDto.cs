using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetSaveEntryDto
    {
        public Guid? Id { get; set; }

        public LocalTime? TimeIn { get; set; }

        public LocalTime? TimeOut { get; set; }

        public Guid? TaskId { get; set; }

        public BillingType BillingType { get; set; }

        public string Comment { get; set; }
    }
}
