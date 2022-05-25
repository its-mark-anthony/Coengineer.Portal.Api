using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanySetting : DbEntityBase
    {
        public Guid CompanyId { get; set; }

        public Guid CoreSettingId { get; set; }

        public string Value { get; set; }

        public virtual CoreSetting CoreSetting { get; set; }
    }
}