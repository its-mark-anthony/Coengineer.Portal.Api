namespace Coengineer.Portal.Models
{
    public class ReportsCriteria : ReportsCriteriaDto
    {
        public bool SortColumns { get; set; }

        public bool SortFilterColumns { get; set; }

        public bool SortColumnFilterGroups { get; set; }

        public bool SortRowGroups { get; set; }
    }
}
