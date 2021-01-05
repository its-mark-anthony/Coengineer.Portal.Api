namespace Coengineer.Portal.Models
{
    public class UsersCriteria : EntityBaseCriteria
    {
        public string Email { get; set; }

        public bool IncludeCompany { get; set; }

        public bool IncludePosition { get; set; }

        public bool IncludeDepartment { get; set; }

        public bool IncludeRoles { get; set; }

        public bool IncludeProjects { get; set; }

        public bool IncludePermissions { get; set; }

        public bool AvailableForApprover { get; set; }
    }
}
