using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class User : DbEntityBase
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public Guid? CompanyId { get; set; }

        public Guid? DepartmentId { get; set; }

        public virtual Company Company { get; set; }

        public virtual Department Department { get; set; }

        public virtual IEnumerable<UserRole> UserRoles { get; set; }
    }
}
