using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanySettingCategory : DbEntityBase
    {
        public Guid CompanyId { get; set; }

        public Guid SettingCategoryId { get; set; }


        public virtual SettingCategory SettingCategory { get; set; }
    }
}
