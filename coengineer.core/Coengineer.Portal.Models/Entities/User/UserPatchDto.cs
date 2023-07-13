using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class UserPatchDto : IPatchable
    {
        public string EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public Guid? CompanyId { get; set; }

        public Guid? DepartmentId { get; set; }

        public Guid? PositionId { get; set; }

        public bool? IsActive { get; set; }
    }
}
