using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class UsersCriteria : UsersCriteriaDto
    {
        public string Email { get; set; }

        public string UserName { get; set; }

        public bool IncludeCompany { get; set; }

        public bool IncludePosition { get; set; }

        public bool IncludeDepartment { get; set; }

        public bool IncludeRoles { get; set; }

        public bool IncludeProjects { get; set; }

        public bool IncludePermissions { get; set; }

        public bool AvailableForApprover { get; set; }

        public IEnumerable<Guid> Ids { get; set; }
    }
}
