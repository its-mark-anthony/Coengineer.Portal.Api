using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportUpdateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Guid ModuleId { get; set; }

        public Guid ReportTemplateId { get; set; }

        public IEnumerable<ReportColumnSaveDto> ReportColumns { get; set; }
    }
}
