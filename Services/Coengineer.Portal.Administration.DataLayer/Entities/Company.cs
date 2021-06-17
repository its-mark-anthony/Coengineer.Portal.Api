using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Company : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public virtual ICollection<CompanyPosition> CompanyPositions { get; set; }

        public virtual ICollection<CompanyDepartment> CompanyDepartments { get; set; }

        public virtual ICollection<CompanySettingCategory> CompanySettingCategories { get; set; }
    }
}
