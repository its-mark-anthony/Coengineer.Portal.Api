using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportFilterGroupSaveDto
    {
        [PropertyRequired]
        public int DisplayOrder { get; set; }

        [PropertyRequired]
        public string Name { get; set; }

        [PropertyRequired]
        public GroupType GroupType { get; set; }

        [PropertyObject]
        public ICollection<ReportFilterSaveDto> ReportFilters { get; set; }
    }
}
