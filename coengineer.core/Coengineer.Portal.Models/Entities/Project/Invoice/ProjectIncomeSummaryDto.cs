using System.Collections.Generic;
using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectIncomeSummaryDto
    {
        public DateOnly Month { get; set; }
        public List<ProjectIncomeSummaryDataDto> Data { get; set; }
    }

    public class ProjectIncomeSummaryDataDto
    {
        public IncomeValueType Type { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
    }
}