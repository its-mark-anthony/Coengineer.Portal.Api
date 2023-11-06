using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanyDepartment : DbEntityBase
    {
        /* Company Id coming from authentication */
        public Guid CompanyId { get; set; }

        public Guid DepartmentId { get; set; }

        public virtual Department Department { get; set; }
    }
}
