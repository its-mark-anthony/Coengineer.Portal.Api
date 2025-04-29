using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectRevenueDto
    {
        public DateOnly Month { get; set; }
        public List<ProjectRevenueDataDto> Data { get; set; }
    }

    public class ProjectRevenueDataDto
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; }
        public decimal Value { get; set; }
    }
}
