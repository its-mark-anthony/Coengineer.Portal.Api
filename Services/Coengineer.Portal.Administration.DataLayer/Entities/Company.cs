using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Company : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public virtual IEnumerable<CompanyPosition> CompanyPositions { get; set; }

        public virtual IEnumerable<CompanyDepartment> CompanyDepartments { get; set; }

        public virtual IEnumerable<CompanySettingCategory> CompanySettingCategories { get; set; }
    }
}
