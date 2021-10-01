using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportDetailsDto : ReportDto
    {
        public ICollection<ReportFilterDto> ReportFilters { get; set; }

        public ICollection<ReportColumnDto> ReportColumns { get; set; }

        public ICollection<ReportRowGroupDto> ReportRowGroups { get; set; }
    }
}
