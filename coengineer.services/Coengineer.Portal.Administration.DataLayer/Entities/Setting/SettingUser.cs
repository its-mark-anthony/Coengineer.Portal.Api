using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class SettingUser : DbEntityIdBase
    {
        public Guid UserId { get; set; }

        public string Key { get; set; }

        public object Value { get; set; }

        public virtual User User { get; set; }
    }
}
