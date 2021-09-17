using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportFilterGroupDto : EntityBaseDto
    {
        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public GroupType GroupType { get; set; }

        public ICollection<ReportFilterDto> ReportFilters { get; set; }
    }
}
