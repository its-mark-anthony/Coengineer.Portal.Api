using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ReportProjectBudgetLaborResponseDto
    {
        [DisplayName("Name")]
        public string ProjectName { get; set; }

        [DisplayName("Cost Code")]
        public string CostCode { get; set; }

        [DisplayName("Budget Hours")]
        public decimal? BudgetHours { get; set; }

        [DisplayName("Forecast Hours")]
        public decimal? ForecastHours { get; set; }

        [DisplayName("Actual Hours")]
        public decimal? ActualHours { get; set; }

        [DisplayName("Total Hours")]
        public decimal? TotalHours { get; set; }

        [DisplayName("Variant")]
        public decimal? Variant { get; set; }
    }
}
