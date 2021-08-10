using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CoreSettingCategory : DbEntityBase
    {
        public ModuleCode EntityType { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int DisplayOrder { get; set; }

        public virtual ICollection<CoreSetting> CoreSettings { get; set; }
    }
}
