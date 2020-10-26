using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffCriteria
    {
        public Guid? Id { get; set; }

        public Guid? UserId { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Guid? NotId { get; set; }

        public Instant? MinimumDate { get; set; }

        public Instant? MaximumDate { get; set; }
    }
}
