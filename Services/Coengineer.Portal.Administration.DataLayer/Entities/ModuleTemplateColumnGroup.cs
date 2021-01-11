using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplateColumnGroup : DbEntityBase
    {
        public Guid ModuleTemplateId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public GroupType Type { get; set; }

        public IEnumerable<ModuleTemplateColumn> ModuleTemplateColumns { get; set; }
    }
}
