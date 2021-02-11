using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Setting : DbEntityBase
    {
        public Guid SettingCategoryId { get; set; }

        public int DisplayOrder { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DataType Type { get; set; }

        public string Value { get; set; }
    }
}
