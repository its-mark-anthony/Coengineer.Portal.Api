using NodaTime;
using System;

namespace Coengineer.Portal.Models
{
    public class TimeoffsCriteria : TimeoffsCriteriaDto
    {
        public Guid? ApproverId { get; set; }

        public Instant? MinimumDate { get; set; }

        public Instant? MaximumDate { get; set; }

        public string Comment { get; set; }

        public bool SortTimeoff { get; set; }
    }
}
