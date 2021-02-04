using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GeneralSetting : DbEntityBase
    {
        public Guid CompanyId { get; set; }

        public int DisplayOrder { get; set; }

        public string Name { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Value { get; set; }

        public DataType Type { get; set; }

        public virtual IEnumerable<SettingOption> SettingOptions { get; set; }
    }
}
