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
        public string BudgetCost { get; set; }

        [DisplayName("Budget Sell")]
        public string BudgetSell { get; set; }

        [DisplayName("Actual Cost")]
        public string ActualCost { get; set; }

        [DisplayName("Committed Cost")]
        public string CommittedCost { get; set; }

        [DisplayName("Actual Sell")]
        public string ActualSell { get; set; }

        [DisplayName("Cost to Complete")]
        public string CostToComplete { get; set; }

        [DisplayName("GP %")]
        public string GrossProfitPercentage { get; set; }
    }
}
