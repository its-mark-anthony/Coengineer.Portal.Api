using Coengineer.Portal.Shared;
using System;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ReportProjectBudgetRequestDto : IReportBaseDto
    {
        [DisplayName("Project")]
        public Guid ProjectId { get; set; }

        [DisplayName("Budget Type")]
        public BudgetType BudgetType { get; set; }
    }
}
