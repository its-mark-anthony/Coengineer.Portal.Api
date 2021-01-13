using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ModuleTemplateFilterGroupDto : EntityBaseDto
    {
        public Guid ModuleTemplateId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public GroupType Type { get; set; }

        public IEnumerable<ModuleTemplateFilterDto> ModuleTemplateFilters { get; set; }
    }
}
