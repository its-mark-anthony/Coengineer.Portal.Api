namespace Coengineer.Portal.Models
{
    public class ModuleTemplatesCriteria : ModuleTemplatesCriteriaDto
    {
        public bool IncludeModule { get; set; } = true;

        public bool IncludeColumns { get; set; } = true;

        public bool IncludeFilters { get; set; } = true;

        public bool SortTemplates { get; set; } = true;

        public bool SortColumns { get; set; } = true;

        public bool SortFilters { get; set; } = true;
    }
}
