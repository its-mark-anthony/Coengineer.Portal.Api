using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class CoreSettingsCriteria : EntityBaseCriteria
    {
        public ModuleCode? EntityType { get; set; }

        public IEnumerable<Guid> SettingIds { get; set; }
    }
}
