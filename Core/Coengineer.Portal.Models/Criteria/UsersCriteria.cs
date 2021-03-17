using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class UsersCriteria : EntityBaseCriteria
    {
        public string Email { get; set; }

        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string MobilePhone { get; set; }

        public bool IncludeCompany { get; set; }

        public bool IncludePosition { get; set; }

        public bool IncludeDepartment { get; set; }

        public bool IncludeRoles { get; set; }

        public bool IncludeProjects { get; set; }

        public bool IncludeSettings { get; set; }

        public bool IncludePermissions { get; set; }

        public bool AvailableForApprover { get; set; }

        public bool SortSettings { get; set; }

        public ActivationStatus? Status { get; set; }

        public IEnumerable<Guid> Ids { get; set; }

        public IEnumerable<string> Emails { get; set; }
    }
}
