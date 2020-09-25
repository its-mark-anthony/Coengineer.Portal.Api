using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ModuleTemplateSaveDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public Guid ModuleId { get; set; }

        public IEnumerable<ModuleTemplateColumnSaveDto> ModuleTemplateColumns { get; set; }
    }
}
