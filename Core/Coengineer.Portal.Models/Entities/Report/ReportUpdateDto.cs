using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportUpdateDto
    {
        [PropertyRequired]
        public string Name { get; set; }

        [PropertyRequired]
        public string Description { get; set; }

        [PropertyRequired]
        public EntityType EntityType { get; set; }

        [PropertyObject]
        public ICollection<ReportFilterGroupSaveDto> ReportFilterColumnGroups { get; set; }

        [PropertyObject]
        public ICollection<ReportColumnSaveDto> ReportColumns { get; set; }

        [PropertyObject]
        public ICollection<ReportRowGroupSaveDto> ReportRowGroups { get; set; }
    }
}
