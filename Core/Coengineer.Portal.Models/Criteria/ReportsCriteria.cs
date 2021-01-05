namespace Coengineer.Portal.Models
{
    public class ReportsCriteria : EntityBaseCriteria
    {
        public string Name { get; set; }


        public bool IncludeUser { get; set; }

        public bool IncludeModule { get; set; }

        public bool IncludeModuleTemplate { get; set; }

        public bool IncludeColumns { get; set; }

        public bool IncludeFilterColumns { get; set; }

        public bool IncludeRowGroups { get; set; }


        public bool SortColumns { get; set; }

        public bool SortFilterColumns { get; set; }

        public bool SortColumnGroups { get; set; }

        public bool SortColumnFilterGroups { get; set; }

        public bool SortRowGroups { get; set; }
    }
}
