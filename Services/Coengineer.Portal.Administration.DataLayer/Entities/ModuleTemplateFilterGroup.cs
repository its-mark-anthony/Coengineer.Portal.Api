using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplateFilterGroup : DbEntityBase
    {
        public Guid ModuleTemplateId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public GroupType Type { get; set; }

        public virtual ICollection<ModuleTemplateFilter> ModuleTemplateFilters { get; set; }
    }
}
