using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserSettingCategory : DbEntityBase
    {
        public Guid UserId { get; set; }

        public Guid CoreSettingId { get; set; }

        public string Value { get; set; }
    }
}
