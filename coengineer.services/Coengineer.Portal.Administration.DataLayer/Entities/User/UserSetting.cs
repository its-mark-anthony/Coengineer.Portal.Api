using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserSetting : DbEntityBase
    {
        public Guid UserId { get; set; }

        public Guid CoreSettingId { get; set; }

        public string Value { get; set; }

        public virtual CoreSetting CoreSetting { get; set; }
    }
}
