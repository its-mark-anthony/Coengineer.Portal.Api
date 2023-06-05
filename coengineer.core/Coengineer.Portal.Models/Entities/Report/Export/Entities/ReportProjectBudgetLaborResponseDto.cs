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
        public string BudgetHours { get; set; }

        [DisplayName("Budget Cost")]
        public string BudgetCost { get; set; }

        [DisplayName("Budget Sell")]
        public string BudgetSell { get; set; }

        [DisplayName("Actual Hours")]
        public string ActualHours { get; set; }

        [DisplayName("Forecast Hours")]
        public string ForecastHours { get; set; }

        [DisplayName("Actual Cost")]
        public string ActualCost { get; set; }

        [DisplayName("Actual Sell")]
        public string ActualSell { get; set; }

        [DisplayName("Hours To Complete")]
        public string HoursToComplete { get; set; }

        [DisplayName("GP %")]
        public string GrossProfitPercentage { get; set; }
    }
}
