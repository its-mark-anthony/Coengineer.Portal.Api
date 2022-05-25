using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CoreSettingCategory : DbEntityIdBase
    {
        public EntityType EntityType { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public virtual ICollection<CoreSetting> CoreSettings { get; set; }
    }
}
