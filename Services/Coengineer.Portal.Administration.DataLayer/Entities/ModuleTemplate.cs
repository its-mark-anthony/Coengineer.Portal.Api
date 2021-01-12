using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplate : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Guid ModuleId { get; set; }

        public virtual Module Module { get; set; }

        public virtual IEnumerable<ModuleTemplateColumnGroup> ModuleTemplateColumnGroups { get; set; }

        public virtual IEnumerable<ModuleTemplateFilterGroup> ModuleTemplateFilterGroups { get; set; }
    }
}
