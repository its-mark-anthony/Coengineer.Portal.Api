using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class SettingOption : DbEntityBase
    {
        public Guid GeneralSettingId { get; set; }

        public int DisplayOrder { get; set; }

        public string Value { get; set; }

        public string Text { get; set; }
    }
}
