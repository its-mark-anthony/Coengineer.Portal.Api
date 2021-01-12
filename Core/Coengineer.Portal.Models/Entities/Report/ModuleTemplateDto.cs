using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ModuleTemplateDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Guid ModuleId { get; set; }

        public ModuleDto Module { get; set; }

        public IEnumerable<ModuleTemplateColumnGroupDto> ModuleTemplateColumnGroups { get; set; }

        public IEnumerable<ModuleTemplateFilterGroupDto> ModuleTemplateFilterGroups { get; set; }
    }
}