using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateDto
    {
        public EntityType EntityType { get; set; }

        public string Description { get; set; }

        public ICollection<ReportTemplateFilterGroupDto> ReportTemplateFilterGroups { get; set; }

        public ICollection<ReportTemplateColumnGroupDto> ReportTemplateColumnGroups { get; set; }
    }
}
