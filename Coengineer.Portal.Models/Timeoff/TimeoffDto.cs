using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffDto : EntityBaseDto
    {
        public Guid UserId { get; set; }

        public TimeoffStatusCode Status { get; set; }

        public TimeoffType Type { get; set; }

        public TimeoffRange Range { get; set; }

        public LocalDateTime DateFrom { get; set; }

        public LocalDateTime DateTo { get; set; }

        public string Comment { get; set; }

        public int ApprovalSequenceNumber { get; set; }
    }
}
