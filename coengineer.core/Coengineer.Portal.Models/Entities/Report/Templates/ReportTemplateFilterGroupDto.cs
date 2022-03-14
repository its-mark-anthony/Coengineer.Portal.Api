using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateFilterGroupDto
    {
        public string Name { get; set; }

        public ICollection<ReportTemplateFilterDto> ReportTemplateFilters { get; set; }

        public ReportTemplateFilterGroupDto(
            string name, 
            ICollection<ReportTemplateFilterDto> reportTemplateFilters)
        {
            Name = name;
            ReportTemplateFilters = reportTemplateFilters;
        }
    }
}
