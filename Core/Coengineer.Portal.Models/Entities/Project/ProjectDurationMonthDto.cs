using System;

namespace Coengineer.Portal.Models
{
    public class ProjectDurationMonthDto : EntityBaseDto
    {
        public Guid ProjectId { get; set; }

        public string Month { get; set; }
    }
}
