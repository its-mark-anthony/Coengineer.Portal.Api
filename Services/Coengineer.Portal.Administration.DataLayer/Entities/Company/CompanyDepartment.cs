using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanyDepartment : DbEntityBase
    {
        public Guid CompanyId { get; set; }

        public virtual Company Company { get; set; }

        public Guid DepartmentId { get; set; }

        public virtual Department Department { get; set; }
    }
}
