using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class User : DbEntityBase, IActivable
    {
        public string EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public bool IsActive { get; set; }

        public Instant? LastLoginOn { get; set; }

        public Guid? CompanyId { get; set; }

        public Guid? DepartmentId { get; set; }

        public Guid? PositionId { get; set; }

        public virtual Company Company { get; set; }

        public virtual Department Department { get; set; }

        public virtual Position Position { get; set; }

        public virtual Employment Employment { get; set; }

        public virtual ICollection<UserProject> UserProjects { get; set; }

        public virtual ICollection<UserSetting> UserSettings { get; set; }

        public virtual ICollection<EntityModuleApprovalPath> EntityModuleApprovalPaths { get; set; }
    }
}
