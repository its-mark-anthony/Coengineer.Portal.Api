using System;

namespace Coengineer.Portal.Models
{
    public class TaskDurationUpdateDto
    {
        public Guid Id { get; set; }

        public decimal ActualHours { get; set; }
    }
}
