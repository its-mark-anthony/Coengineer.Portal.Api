using System;

namespace Coengineer.Portal.Models
{
    public class DurationMonthDto : EntityBaseDto
    {
        public Guid ProjectId { get; set; }

        public string Month { get; set; }
    }
}
