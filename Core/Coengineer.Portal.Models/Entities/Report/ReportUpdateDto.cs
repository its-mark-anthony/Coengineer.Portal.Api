using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportUpdateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Guid ModuleId { get; set; }

        public Guid ModuleTemplateId { get; set; }

        public IEnumerable<ReportColumnGroupSaveDto> ReportColumnGroups { get; set; }

        public IEnumerable<ReportFilterColumnGroupSaveDto> ReportFilterColumnGroups { get; set; }

        public IEnumerable<ReportRowGroupSaveDto> ReportRowGroups { get; set; }
    }
}
