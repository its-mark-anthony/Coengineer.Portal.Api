using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Guid OwnerUserId { get; set; }

        public Guid ModuleId { get; set; }

        public Guid ReportTemplateId { get; set; }

        public UserDto OwnerUser { get; set; }

        public ModuleDto Module { get; set; }

        public ReportTemplateDto ReportTemplate { get; set; }

        public IEnumerable<ReportColumnDto> ReportColumns { get; set; }
    }
}
