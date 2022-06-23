using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ReportProjectBudgetMaterialResponseDto
    {
        [DisplayName("Name")]
        public string ProjectName { get; set; }

        [DisplayName("Cost Code")]
        public string CostCode { get; set; }

        [DisplayName("Budget Cost")]
        public decimal? BudgetCost { get; set; }

        [DisplayName("Forecast Cost")]
        public decimal? ForecastCost { get; set; }

        [DisplayName("Actual Cost")]
        public decimal? ActualCost { get; set; }

        [DisplayName("Total Cost")]
        public decimal? TotalCost { get; set; }

        [DisplayName("Sell")]
        public decimal? Sell { get; set; }
    }
}
