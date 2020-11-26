using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ModuleTemplateColumnGroupSaveDto
    {
        public Guid Id { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public GroupType Type { get; set; }

        public IEnumerable<ModuleTemplateColumnSaveDto> ReportColumns { get; set; }
    }
}
