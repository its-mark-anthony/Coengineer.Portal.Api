using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportTemplateDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Guid ModuleId { get; set; }

        public ModuleDto Module { get; set; }

        public IEnumerable<ReportTemplateColumnDto> ReportTemplateColumns { get; set; }
    }
}