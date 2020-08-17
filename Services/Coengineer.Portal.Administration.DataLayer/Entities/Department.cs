using System.Collections.Generic;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class Department : DbEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public DepartmentType Type { get; set; }

        public virtual IEnumerable<CompanyDepartment> CompanyDepartments { get; set; }
    }
}
