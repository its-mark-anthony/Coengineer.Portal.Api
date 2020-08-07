using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportDetailsDto : ReportDto
    {
        public UserDto User { get; set; }

        public ModuleDto Module { get; set; }

        public ReportTemplateDto ReportTemplate { get; set; }

        public IEnumerable<ReportColumnDto> ReportColumns { get; set; }
    }
}
