using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportDetailsDto : ReportDto
    {
        public UserDto User { get; set; }

        public ModuleDto Module { get; set; }

        public ModuleTemplateDto ModuleTemplate { get; set; }

        public IEnumerable<ReportColumnGroupDto> ReportColumnGroups { get; set; }

        public IEnumerable<ReportFilterColumnGroupDto> ReportFilterColumnGroups { get; set; }

        public IEnumerable<ReportRowGroupDto> ReportRowGroups { get; set; }
    }
}
