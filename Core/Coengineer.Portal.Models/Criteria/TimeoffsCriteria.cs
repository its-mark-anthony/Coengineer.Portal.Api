using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class TimeoffsCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public Instant? MinimumDate { get; set; }

        public Instant? MaximumDate { get; set; }

        public Guid? NotId { get; set; }

        
        public bool IncludeHistory { get; set; }
    }
}
