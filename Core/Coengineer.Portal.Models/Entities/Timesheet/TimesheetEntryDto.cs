using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimesheetEntryDto : EntityBaseDto
    {
        public LocalTime TimeIn { get; set; }

        public LocalTime TimeOut { get; set; }

        public decimal TotalHours { get; set; }

        public TimeExpense TimeExpense { get; set; }

        public Guid TaskId { get; set; }

        public string Comment { get; set; }
    }
}
