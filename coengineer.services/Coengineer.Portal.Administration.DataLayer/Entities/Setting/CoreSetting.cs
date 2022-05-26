using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CoreSetting : DbEntityIdBase
    {
        public Guid CoreSettingCategoryId { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DataType Type { get; set; }

        public string DefaultValue { get; set; }

        public virtual CoreSettingCategory CoreSettingCategory { get; set; }
    }
}
