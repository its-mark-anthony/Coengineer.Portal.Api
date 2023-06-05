using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Models
{
    public class ProjectResourceSummaryDto
    {
        public Guid TaskId { get; set; }

        public string TaskName { get; set; }

        public List<ProjectResourceDto> ProjectResources { get; set; }

    }

    public class ProjectResourceDto : EntityBaseDto
    {
        public Guid UserId { get; set; }

        public string FullName { get; set; }

        public string Title { get; set; }

        public string YearsOfExperience { get; set; }

        public decimal BillableHours { get; set; }

        public decimal NonBillableHours { get; set; }

        public decimal Utilisation => NonBillableHours != 0 && BillableHours != 0 ?
            NonBillableHours / BillableHours * 100 : 0M;
    }
}
